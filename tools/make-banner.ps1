# Takes the README banner (images/banner.png, 1280 x 640) from the running app with headless Edge.
# The menu covers the scene, so the script starts a game, jumps, and takes the picture on the way down.
# Start the app first:  dotnet run --project src/ParachuteJumper
# Then run with Windows PowerShell:  powershell -File tools\make-banner.ps1
param(
    [string]$Url = "http://localhost:5231/?lang=en",
    [string]$Out = (Join-Path $PSScriptRoot "..\images\banner.png"),
    [string]$Edge = "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe",
    [int]$Port = 9331
)

$ErrorActionPreference = 'Stop'
$Out = [System.IO.Path]::GetFullPath($Out)
New-Item -ItemType Directory -Force (Split-Path $Out) | Out-Null
$work = Join-Path ([System.IO.Path]::GetTempPath()) ("parachutejumper-banner-" + [guid]::NewGuid())

$play = @'
(async () => {
    const until = async done => { while (!done()) await new Promise(r => setTimeout(r, 10)); };
    const $ = s => document.querySelector(s);
    const x = s => +$(s).getAttribute('transform').match(/translate\((\S+)/)[1];
    await until(() => $('.menu .go'));
    $('.menu .go').click();
    await until(() => !$('.menu') && x('.plane') > 330 && x('.plane') < 370);
    $('.controls .jump').click();
    await new Promise(r => setTimeout(r, 3500));
    await until(() => $('.plane circle[r="20"]'));   // the red light is on
})()
'@

function Invoke-Page([string]$method, [hashtable]$parameters) {
    $script:id++
    $none = [Threading.CancellationToken]::None
    $json = @{ id = $script:id; method = $method; params = $parameters } | ConvertTo-Json -Depth 5 -Compress
    $socket.SendAsync([ArraySegment[byte]][Text.Encoding]::UTF8.GetBytes($json), 'Text', $true, $none).Wait()
    $buffer = New-Object byte[] 65536
    $stream = New-Object System.IO.MemoryStream
    do {
        $part = $socket.ReceiveAsync([ArraySegment[byte]]$buffer, $none)
        if (-not $part.Wait(45000)) { throw "No answer to $method" }
        $stream.Write($buffer, 0, $part.Result.Count)
    } until ($part.Result.EndOfMessage)
    $answer = [Text.Encoding]::UTF8.GetString($stream.ToArray()) | ConvertFrom-Json
    if ($answer.error -or $answer.result.exceptionDetails) { throw "$method failed" }
    $answer.result
}

$browser = Start-Process $Edge -PassThru -WindowStyle Hidden -ArgumentList '--headless=new', '--disable-gpu', '--hide-scrollbars',
    '--force-device-scale-factor=1', '--window-size=1280,640', "--remote-debugging-port=$Port", "--user-data-dir=$work", $Url
$socket = New-Object System.Net.WebSockets.ClientWebSocket
try {
    $page = $null
    for ($i = 0; $i -lt 50 -and -not $page; $i++) {
        Start-Sleep -Milliseconds 200
        try { $page = Invoke-RestMethod "http://127.0.0.1:$Port/json" | ForEach-Object { $_ } | Where-Object { $_.type -eq 'page' -and $_.url -like "$(($Url -split '\?')[0])*" } } catch { }
    }
    if (-not $page) { throw "Edge did not open $Url - is the app running?" }
    $socket.ConnectAsync([Uri]$page.webSocketDebuggerUrl, [Threading.CancellationToken]::None).Wait()
    Invoke-Page 'Emulation.setDeviceMetricsOverride' @{ width = 1280; height = 640; deviceScaleFactor = 1; mobile = $false } | Out-Null
    Invoke-Page 'Runtime.evaluate' @{ expression = $play; awaitPromise = $true } | Out-Null
    $shot = Invoke-Page 'Page.captureScreenshot' @{ format = 'png' }
    [System.IO.File]::WriteAllBytes($Out, [Convert]::FromBase64String($shot.data))
    Invoke-Page 'Browser.close' @{} | Out-Null
}
finally {
    $socket.Dispose()
    if (-not $browser.WaitForExit(3000)) { Stop-Process -Id $browser.Id -Force -ErrorAction SilentlyContinue }
    Remove-Item -Recurse -Force $work -ErrorAction SilentlyContinue
}
Write-Host "Wrote $Out"
