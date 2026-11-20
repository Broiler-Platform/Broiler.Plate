// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using System;
using Broiler.Graphics.Color;
using Broiler.Graphics.Imaging;
using Broiler.Graphics.Paging;

namespace Broiler.Plate;

/// <summary>
/// Helpers for presenting pages returned by <see cref="Broiler.UI.IUiScanHost"/> in the Plate image viewer.
/// </summary>
// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=TBF
// Broiler-Human:        PENDING
internal static class PlateScanPages
{
    /// <summary>
    /// Extracts the first page of <paramref name="pages"/> as a <see cref="BPixelBuffer"/> so the
    /// viewer can display it in the image view.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=3; Fingerprint=TBF
    // Broiler-Human:        PENDING
    internal static bool TryExtractFirstPagePixels(IBPageSource? pages, out BPixelBuffer pixels)
    {
        if (pages is null || pages.PageCount <= 0)
        {
            pixels = null!;
            return false;
        }

        BPage page = pages.GetPage(0);
        foreach (BPixelBuffer embedded in page.Images.Values)
        {
            pixels = embedded;
            return true;
        }

        int width = Math.Max(1, (int)Math.Round(page.Size.Width));
        int height = Math.Max(1, (int)Math.Round(page.Size.Height));
        using var bitmap = new BBitmap(width, height);
        bitmap.Clear(BColor.White);
        pixels = bitmap.ToPixelBuffer();
        return true;
    }
}
