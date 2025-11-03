<#
.SYNOPSIS
 One-command publish + deploy for MayaAutoInventory to Hostinger VPS (no root required)
#>

# ===== CONFIG =====
$ProjectDir  = "C:\Users\niilu\OneDrive - NUST\Documents\Maya Auto\MayaAutoInventory"
$PublishDir  = "$ProjectDir\publish"
$RemoteUser  = "mayaapp"
$RemoteHost  = "77.37.124.66"
$RemotePath  = "/home/mayaapp/htdocs/maya-auto.cyberbridgetechnology.com"
$RestartCmd  = "~/services/mayaauto-run.sh"
# ==================

$ErrorActionPreference = "Stop"
function Info($m){Write-Host "[INFO] $m" -ForegroundColor Cyan}
function Ok($m){Write-Host "[OK]   $m" -ForegroundColor Green}
function Warn($m){Write-Host "[WARN] $m" -ForegroundColor Yellow}

# --- Step 1. Validate project
if (-not (Test-Path $ProjectDir)) { throw "ProjectDir not found: $ProjectDir" }
$csproj = Get-ChildItem -Path $ProjectDir -Filter *.csproj | Select-Object -First 1
if (-not $csproj) { throw "No .csproj file found in $ProjectDir" }

# --- Step 2. Publish .NET project
Push-Location $ProjectDir
Info "Publishing MayaAutoInventory (Release)..."
dotnet publish -c Release -o $PublishDir | Out-Host
Pop-Location

if (-not (Test-Path $PublishDir)) { throw "Publish failed: folder not found $PublishDir" }
Ok "Publish complete: $PublishDir"

# --- Step 3. Upload via SCP (replace files on server)
$SshTarget   = "$RemoteUser@$RemoteHost"
$RemoteSpec  = "$SshTarget`:$RemotePath"   # NOTE: escape the colon with backtick or use $($SshTarget):$RemotePath
Info ("Uploading to {0} ..." -f $RemoteSpec)

# Clean remote folder (keep folder but remove contents)
ssh -o PubkeyAuthentication=no "$SshTarget" "rm -rf '$RemotePath'/*"

# Copy new build
scp -r "$PublishDir\*" "$RemoteSpec/"

Ok "Upload completed."

# --- Step 4. Restart app (user-run script)
Info "Restarting app with $RestartCmd ..."
# Re-export dotnet path to be safe, then run your user restart script
ssh -o PubkeyAuthentication=no "$SshTarget" "export DOTNET_ROOT=\$HOME/.dotnet; export PATH=\$HOME/.dotnet:\$PATH; $RestartCmd"

# --- Step 5. Confirm
Ok "Deployment done!"
Write-Host ""
Write-Host "✅ App deployed successfully!" -ForegroundColor Green
Write-Host "🌐 Check it at: https://maya-auto.cyberbridgetechnology.com" -ForegroundColor White
