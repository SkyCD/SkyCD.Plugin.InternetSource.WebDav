[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.InternetSource.WebDav?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.InternetSource.WebDav?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.InternetSource.WebDav/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.InternetSource.WebDav/plugin-tests.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.InternetSource.WebDav/actions/workflows/plugin-tests.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.InternetSource.WebDav/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.InternetSource.WebDav/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# WebDAV Internet Source

WebDAV is a protocol for reading and writing files over ordinary web connections (HTTP). Many
network storage devices and cloud file services share folders through it, so this plugin lets
SkyCD browse and catalog the files on those servers as "internet sources": the remote folders
appear in your SkyCD catalog like any other folder, with file names, sizes, and modification
dates, without copying anything first. Both plain WebDAV and secure WebDAV (over HTTPS) are
supported.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "WebDAV Internet Source" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.InternetSource.WebDav.*.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.InternetSource.WebDav/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the plugin files into a new folder
   under your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

## Usage

1. In the SkyCD main window, click **Add** on the toolbar to open the **Add To List** dialog and
   choose **From Internet**.
2. Pick the server type from the **Source** list: **webdavs** (secure, port 443) or **webdav**
   (port 80).
3. Fill in the setup fields:
   - **Host**: the server name or address, for example `files.example.com`.
   - **Port**: pre-filled with the default for the chosen type; change it only if the server
     listens elsewhere.
   - **Remote folder**: the path to catalog, for example `/pub/docs`.
   - **Username** and **Password**: the account the server requires, or tick **Anonymous** for
     servers that allow access without a login.
4. Optionally tick **Sync automatically** so SkyCD refreshes the folder when the server changes.
5. Confirm. SkyCD connects to the server, reads the remote folder, and creates a catalog folder
   whose entries mirror the files on the server. Each entry keeps its name, size, and last
   modification date.

You can also drag a `webdav://server/folder` address onto the SkyCD window; the same setup form
opens. Files in a WebDAV folder can be copied out to your computer like local entries.

If something goes wrong, the setup form reports it before the folder is created:

- The server cannot be reached: "Could not connect to the WebDAV server at host:port." Check the
  host, port, and your network connection.
- The credentials are wrong: "The WebDAV server did not accept the credentials." Re-enter the
  username and password.
- The path does not exist: "WebDAV folder was not found." Check the remote folder spelling.
- The host or port is invalid: "Enter a valid server host and port."

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.InternetSource.WebDav/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK; check out [SkyCD](https://github.com/SkyCD/SkyCD) at `main`
  under `.host/SkyCD` (or point the MSBuild property `SkyCDHostRoot` at that checkout);
  restore requires access to the SkyCD GitHub Packages feed.
- Build and test: `dotnet build src/SkyCD.Plugin.InternetSource.WebDav/SkyCD.Plugin.InternetSource.WebDav.csproj -c Release`
  and `dotnet test tests/SkyCD.Plugin.InternetSource.WebDav.Tests/SkyCD.Plugin.InternetSource.WebDav.Tests.csproj -c Release`.
- After a version bump merges, tag the commit with the package version prefixed by `v`. GitHub
  Actions builds the package, publishes it to GitHub Packages, and attaches it to the GitHub
  Release. The Pages workflow regenerates the marketplace manifest and the NuGet registration feed
  from published releases:
  [marketplace manifest](https://skycd.github.io/SkyCD.Plugin.InternetSource.WebDav/plugins.json) ·
  [NuGet service index](https://skycd.github.io/SkyCD.Plugin.InternetSource.WebDav/index.json).

This plugin is BSD-2-Clause licensed. Its WebDAV transport is built on the
[WebDavClient](https://github.com/skazantsev/WebDavClient) package (MIT), whose license text is
shipped inside the plugin package as `WebDav.Client.LICENSE.txt`.