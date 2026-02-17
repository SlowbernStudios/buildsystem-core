# Slowbern Build System - Core

**Free Unity build automation foundation with multi-platform support and configuration management.**

## Overview

Slowbern Build System Core is a free Unity Editor package that provides a professional build automation system for Unity projects. It supports multi-platform builds, Steam/Non-Steam variants, and comprehensive configuration management.

## Features

### 🎯 Core Functionality

- **Multi-Platform Support**: Windows, macOS, Linux builds
- **Build Variants**: Steam and Non-Steam builds for each platform
- **Configuration System**: ScriptableObject-based settings
- **Build History**: Track and manage build history
- **Progress Tracking**: Real-time build progress and logging
- **Error Handling**: Comprehensive error reporting and recovery

### 🔧 Build Options

- **Compression**: Automatic zip creation for builds
- **Validation**: Build integrity checking
- **Steam Manager**: Basic Steam component toggling
- **File Management**: Organized output with date folders
- **Custom Naming**: Configurable file naming patterns

### 📦 Available Upgrades

This Core package provides essential build automation. For advanced features, consider our premium add-ons:

- **Plus Package**: Direct Steamworks SDK integration, depot management, and Steam uploads
- **Pro Package**: Upload handlers (S3, Dropbox, Google Drive), Discord/Slack notifications, analytics

**Purchase Options**: Premium add-ons are available exclusively on the Unity Asset Store. Visit the Asset Store to upgrade your build system.

Visit [Slowbern Studios](https://slowbern.dev) for more information.

## Steam Integration

The Core package includes **basic Steam support** for compatibility:

### Basic Steam Features

- **Steam Manager Toggling**: Automatically enables/disables SteamManager GameObject
- **Steam Build Variants**: Creates builds with Steam components enabled
- **Compatibility**: Works with scenes containing SteamManager objects

### Advanced Steam Features (Plus Package)

For direct Steam integration, upgrade to the **Plus Package**:

- Direct Steamworks SDK integration
- Programmatic depot creation and management
- Direct Steam uploads (no external tools)
- Build branch management (beta, preview, etc.)
- Steam build monitoring and analytics

See the Plus package documentation for advanced Steam features.

## Installation

### Unity Asset Store (Recommended)

**Core Package**: Available for free on the Unity Asset Store
1. Open Unity Package Manager (`Window > Package Manager`)
2. Search for "Slowbern Build System - Core"
3. Click "Download" and "Import"

**Premium Add-ons**: Plus and Pro packages available for purchase on the Unity Asset Store

### Via Git URL (Free Core Only)

1. Open Unity Package Manager (`Window > Package Manager`)
2. Click the `+` button and select "Add package from git URL"
3. Enter: `https://github.com/slowbern/buildsystem-core.git`

### Manual Installation

1. Download the package from GitHub
2. Extract to your project's `Packages` folder
3. Unity will automatically detect and import the package

## Quick Start

1. **Open the Build Window**: `Tools > Slowbern > Build System`
2. **Configure Settings**: Set your game name, version, and build targets
3. **Choose Platforms**: Enable Windows, Mac, and/or Linux builds
4. **Select Variants**: Choose Steam and/or Non-Steam builds
5. **Start Build**: Click "Start Build" to begin the process

## Configuration

### Basic Settings

- **Game Name**: Your game's display name
- **Version**: Current build version (semantic versioning recommended)
- **Output Directory**: Where builds are saved (default: "Builds")

### Build Targets

Configure each platform:

- **Enabled**: Whether to build this platform
- **Steam**: Build Steam variant
- **Non-Steam**: Build distribution variant

### Build Options

- **Steam Variants**: Enable/disable Steam builds
- **Non-Steam Variants**: Enable/disable distribution builds
- **Compress Builds**: Create zip files for each build
- **Validate Builds**: Check build integrity after completion

## Requirements

- **Unity Version**: 2021.3 LTS or later
- **Platforms**: Windows, macOS, Linux
- **.NET Version**: .NET Standard 2.1

## Support

- **Documentation**: [GitHub Wiki](https://github.com/slowbern/buildsystem-core/wiki)
- **Issues**: [GitHub Issues](https://github.com/slowbern/buildsystem-core/issues)
- **Email**: [butch@slowbern.dev](mailto:butch@slowbern.dev)

## License

This package is released under the MIT License. See [LICENSE.md](LICENSE.md) for details.
