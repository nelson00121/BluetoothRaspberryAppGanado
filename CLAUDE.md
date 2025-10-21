# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a .NET 9.0 console application that interfaces with RFID hardware using the MfRc522 chip. The application continuously reads RFID cards and outputs their UID values to the console.

## Development Commands

### Build and Run
```bash
dotnet build                # Build the project
dotnet run                  # Run the application
dotnet clean               # Clean build artifacts
```

### Development
```bash
dotnet restore             # Restore NuGet packages
dotnet build --configuration Release  # Build for release
```

## Architecture

### Hardware Integration
- Uses SPI communication (SpiDevice) to interface with MfRc522 RFID reader
- GPIO controller manages hardware pins (reset pin 25)
- Configured for 5 MHz clock frequency with SPI Mode 0

### Main Components
- **Program.cs**: Single-file application containing the main RFID reading loop
- **Dependencies**: 
  - Iot.Device.Bindings (v4.0.1) for hardware abstraction
  - System.Device.Gpio and System.Device.Spi for low-level hardware access

### Application Flow
1. Initialize SPI connection and GPIO controller
2. Configure MfRc522 RFID reader
3. Enter continuous polling loop listening for ISO14443 Type A cards
4. Display card UID when detected
5. Exit on keyboard input

## Hardware Requirements
- Raspberry Pi or compatible device with SPI support
- MfRc522 RFID reader module
- Proper GPIO pin connections (reset pin 25)

## Code Structure Notes
- Application uses `using` statements for proper resource disposal
- Mixed Spanish/English comments in current codebase
- Hardcoded timing values (300ms card detection timeout, 7s sleep after detection)