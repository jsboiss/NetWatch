# NetWatch

Real-time network traffic dashboard with a neon aesthetic, built in C# with SkiaSharp.

<img width="975" height="375" alt="image" src="https://github.com/user-attachments/assets/a280312c-aed5-4cf6-a887-8486822462c7" />

![Platform](https://img.shields.io/badge/platform-Windows-blue)
![.NET](https://img.shields.io/badge/.NET-10.0-purple)

## Overview

NetWatch monitors your network adapters in real time, displaying live traffic as smooth scrolling waveform graphs at 60fps. It reads directly from `System.Net.NetworkInformation` at 100ms intervals, giving accurate per-adapter byte rates without relying on Windows Performance Counters.

## Features

- Live RX/TX waveform graphs with neon glow rendering
- 60fps smooth scrolling animation
- Per-adapter breakdown with live rates
- Session totals and peak tracking
- Neon terminal aesthetic rendered via SkiaSharp

## Requirements

- Windows
- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Getting Started

```bash
git clone https://github.com/yourusername/NetWatch.git
cd NetWatch
dotnet run --project src/NetWatch.App
```

## Project Structure

```
src/
  NetWatch.App/        # WinForms host, entry point
  NetWatch.Core/       # Models, ring buffer, aggregator
  NetWatch.Platform/   # Windows network metrics via NetworkInterface
  NetWatch.Rendering/  # SkiaSharp widgets and theme
```

## Tech

- **SkiaSharp** — 2D hardware-accelerated rendering
- **System.Net.NetworkInformation** — native network adapter stats
- **WinForms** — lightweight native window host
