Set-Location -LiteralPath $PSScriptRoot
$base="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
& "$base\csc.exe" /nologo "/r:$base\System.Runtime.dll" "/r:$base\System.Runtime.InteropServices.WindowsRuntime.dll" "/r:$base\System.Threading.Tasks.dll" /r:System.Web.Extensions.dll "/r:$base\System.Runtime.WindowsRuntime.dll" "/r:$env:windir\System32\WinMetadata\Windows.Foundation.winmd" "/r:$env:windir\System32\WinMetadata\Windows.Media.winmd" "/r:$env:windir\System32\WinMetadata\Windows.Devices.winmd" "/r:$env:windir\System32\WinMetadata\Windows.Storage.winmd" "/r:$base\System.IO.dll" /r:System.Management.dll /target:winexe /out:Cove.exe "/r:$base\WPF\WindowsBase.dll" "/r:$base\WPF\PresentationCore.dll" "/r:$base\WPF\PresentationFramework.dll" "/r:$base\System.Xaml.dll" Cove.cs






