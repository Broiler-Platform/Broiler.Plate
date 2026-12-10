# Broiler Plate roadmap

Plate is a preview viewer for documents, images, and folder galleries. This roadmap tracks Plate-specific work. Its release artifacts also feed the Broiler Platform Suite. [Feature card](../FEATURE_CARD.md)

## Delivered

| Work | Current state |
| --- | --- |
| Shared viewer and platform heads | Windows, Linux, and WebAssembly share the viewer, image controls, zoom, and file diagnostics. All three register PDF support. |
| Folder browsing | Desktop galleries provide background thumbnails and restore scroll position after opening a file. The browser head provides a picker-backed gallery. |
| Desktop print and scan | Windows print and WIA scanning are wired. Linux offers CUPS printing and SANE scanning when available. PDF printing observes the file's permissions. |
| Markdown table display | Plate pins Markdown codec `0.1.0-preview.40`. The shared codec imports pipe tables as structured cells, and the read-only editor renders them. |
| Release automation | Windows and Linux package targets and an AOT WebAssembly artifact are wired. The web producer verifies archive integrity and checks browser startup in Chromium, Firefox, and WebKit. |

## Next validation

| Work | Exit criteria |
| --- | --- |
| Verify the next web publish | A fresh run completes artifact creation, extracted-archive browser tests, and draft release assembly. The producer and deployment validators now accept stable three- and four-part .NET 10 workload-set versions. |
| Cover Markdown tables in Plate end to end | Open a pipe-table fixture through Plate's file workflow and assert that adjacent cells render on the same row. The shared Markdown codec already covers parsing and read-only viewer layout. |
| Verify desktop device paths | Exercise Windows WIA and Linux SANE with available scanners and confirm cancellation and first-page preview. Verify Windows print and Linux CUPS output, including the PDF permission cases. |
| Complete human review | Record review decisions through the existing assurance workflow and confirm the release review check passes. [Human review register](../HUMAN_REVIEW.md) |

## Current limits

The browser relies on user-selected files and folders. Print and Scan are desktop commands. At high zoom, large images are clipped to the viewport. Plate's role is read-only viewing and acquisition.
