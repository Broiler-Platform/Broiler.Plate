# Feature Card: Broiler Plate

## Identity

| Field | Value |
| --- | --- |
| Name | Broiler Plate (`Broiler.Plate`) |
| Kind | Read-only document and image viewer |
| Status | Preview. The checkout defaults to `0.1.0-preview.1`. Human review is pending. |
| Platforms | Windows (Direct2D), Linux (X11/OpenGL), and WebAssembly (browser canvas) on .NET 10 |
| Entry points | `Broiler.Plate.Windows`, `Broiler.Plate.Linux`, `Broiler.Plate.WebAssembly`, and the shared `Broiler.Plate.Core` |
| References | [README](README.md), [roadmap](docs/roadmap.md), [human review](HUMAN_REVIEW.md), [package versions](Directory.Packages.props) |

## Short Brief

Broiler Plate opens documents and images and browses folders as thumbnail galleries. The same read-only viewer runs on Windows, Linux, and in the browser, with native printing and scanning on desktop where the required services are available.

## Medium Brief

Plate renders the shared Broiler document model through `StandardRichEdit`, with text selection and copy. Its format catalog recognizes RTF, DOCX, HTML, and Markdown, and each platform adds the PDF codec. The shared Markdown codec imports pipe tables as structured cells. Image files use `StandardImageView` and the managed image codecs.

Images start fitted to the window. Image and document zoom are independent, with presets from 25% to 400%. Failed opens retain the visible file, and the Notes dialog shows codec diagnostics. The folder gallery supports keyboard and mouse navigation and restores the previous gallery position after a file is opened. On desktop, Plate integrates with system printing and scanner services. The browser uses file and directory pickers.

## Full Brief

### Overview and architecture

`Broiler.Plate.Core` owns the `PlateApp` shell, format selection, viewing state, gallery, zoom, and print and scan commands. Platform heads supply file access, rendering, input, and native services. Shared Broiler packages provide document and image decoding.

### Feature inventory

| Feature | Status | Details |
| --- | --- | --- |
| Documents | Implemented | RTF, DOCX, HTML, Markdown, and PDF. Supports selection, copy, and file diagnostics. Pipe-table import and layout come from the Markdown codec and shared viewer. Plate pins Markdown codec `0.1.0-preview.40`. |
| Images and zoom | Implemented | PNG, JPEG, GIF, BMP, TIFF, and WebP through registered image decoders. Images start at Fit to Window. Images larger than the viewport are centered and clipped. |
| Folder gallery | Implemented | Thumbnail previews, keyboard navigation, and return to the previous gallery position. Desktop thumbnails load in the background and are cached in memory. The browser gallery uses files supplied by the directory picker. |
| Printing | Implemented on desktop | Windows print host and Linux CUPS when available. PDF permissions can disable printing or limit it to 150 dpi. |
| Scanning | Implemented on desktop | Windows WIA and Linux SANE when available. Plate previews the first scanned page and reports the number acquired. |
| WebAssembly packaging | Implemented | The publish workflow is configured to create a trimmed AOT web artifact and run smoke tests on the extracted archive. |

### Surfaces, formats, and integrations

Open, Open Folder, Back to Gallery, Zoom, and file Notes are available across the viewer. Print and Scan depend on the desktop host. Browser file access is through user-selected files and folders.

### Dependencies and ecosystem

Plate consumes `Broiler.Documents` and its codecs, `Broiler.Graphics`, `Broiler.Media`, `Broiler.Input`, `Broiler.UI`, and `Broiler.Hosting`. The Broiler Platform Suite can use Plate as its document and image viewer.

### Quality and review

The preview processes user-supplied documents and images. The [human review register](HUMAN_REVIEW.md) is pending. The [CI workflow](.github/workflows/ci.yml) builds the platform heads, runs the Windows test suite, and checks Linux NativeAOT startup. [Apache License 2.0](LICENSE).

### Build, run, and test

```powershell
dotnet build Broiler.Windows.Plate.slnx -c Release
dotnet run --project src/Broiler.Plate.Windows/Broiler.Plate.Windows.csproj -c Release
dotnet build Broiler.Linux.Plate.slnx -c Release
dotnet test Broiler.Plate.Tests.slnx -c Release
# WebAssembly requires the wasm-tools workload.
dotnet publish src/Broiler.Plate.WebAssembly/Broiler.Plate.WebAssembly.csproj -c Release
```
