# ParsecHDR

Automatically disables HDR when a Parsec connection is detected, and re-enables it when the session ends.

## Why

Parsec does not natively support HDR. When HDR is left enabled during a Parsec session, bright content becomes blinding. This tool handles the toggle automatically.

## How it works

- Runs quietly in the system tray.
- Monitors Parsec's UDP endpoints via WMI.
- When a UDP endpoint appears under port 22122 (indicating an active stream), HDR is disabled.
- When the stream ends, HDR is restored.

## Requirements

- Windows 10 or 11
- [.NET 8 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)
- A display that supports HDR

## Building

```bash
dotnet publish -c Release -r win-x64
```

The executable will be at:

```
bin\Release\net8.0-windows\win-x64\publish\ParsecHDR.exe
```

This produces a single-file `.exe` (~150 KB) that requires the .NET 8 runtime.

## Running

Simply run `ParsecHDR.exe`. It minimizes to the system tray. Right-click the tray icon to:

- View current HDR status
- Toggle debug logging
- Toggle "Run on startup"
- Open the log folder
- Exit

## Troubleshooting

If the app is not working as expected:

1. Right-click the tray icon and enable **Debug logging**.
2. Reproduce the issue.
3. Right-click the tray icon and select **Open log folder**.
4. Attach `parsec-hdr.log` to your GitHub issue.