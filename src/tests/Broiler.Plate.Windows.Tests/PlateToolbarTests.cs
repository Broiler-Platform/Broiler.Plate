// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using Broiler.Graphics.Color;
using Broiler.Graphics.Geometry;
using Broiler.Graphics.RenderList;
using Broiler.UI;
using Broiler.UI.Button.Standard;
using Broiler.UI.Dialog.Standard;
using Broiler.UI.FileDialog.Standard;
using Broiler.UI.Toolbar;
using Xunit;

namespace Broiler.Plate.Windows.Tests;

public sealed class PlateToolbarTests
{
    [Fact]
    public void Toolbar_Contains_All_Actions_With_Icons_And_Tooltips()
    {
        using var host = new PlateUiHost(() => new BSize(1200, 800), () => 1, () => { }, _ => { });
        using var app = new PlateApp(host, () => { });

        Assert.NotNull(app.OpenButton);
        Assert.NotNull(app.OpenFolderButton);
        Assert.NotNull(app.CloseButton);
        Assert.NotNull(app.PrintButton);
        Assert.NotNull(app.ScanButton);
        Assert.NotNull(app.GalleryButton);
        Assert.NotNull(app.UpFolderButton);
        Assert.NotNull(app.ZoomOutButton);
        Assert.NotNull(app.ZoomCombo);
        Assert.NotNull(app.ZoomInButton);
        Assert.NotNull(app.ZoomResetButton);
        Assert.NotNull(app.ZoomFitButton);
        Assert.NotNull(app.NotesButton);
        Assert.NotNull(app.AboutButton);

        StandardButton[] iconButtons =
        [
            app.OpenButton!,
            app.OpenFolderButton!,
            app.CloseButton!,
            app.PrintButton!,
            app.ScanButton!,
            app.GalleryButton!,
            app.UpFolderButton!,
            app.ZoomOutButton!,
            app.ZoomInButton!,
            app.ZoomResetButton!,
            app.ZoomFitButton!,
            app.NotesButton!,
            app.AboutButton!,
        ];

        foreach (StandardButton button in iconButtons)
        {
            Assert.Contains(button, app.Toolbar.Children);
            Assert.NotNull(button.IconPainter);
            Assert.False(string.IsNullOrWhiteSpace(button.ToolTipText));
            Assert.Equal(16, button.IconExtent);
            Assert.Equal(30, button.PreferredSize.Width);
            Assert.Equal(30, button.PreferredSize.Height);
        }

        Assert.Contains(app.ZoomCombo!, app.Toolbar.Children);
        Assert.False(string.IsNullOrWhiteSpace(app.ZoomCombo!.ToolTipText));

        Assert.Equal(UiToolbarBreak.Gap, app.Toolbar.GetBreakBefore(app.GalleryButton!));
        Assert.Equal(UiToolbarBreak.Gap, app.Toolbar.GetBreakBefore(app.ZoomOutButton!));
        Assert.Equal(UiToolbarBreak.Gap, app.Toolbar.GetBreakBefore(app.NotesButton!));
    }

    [Fact]
    public void Toolbar_Icons_Draw_Geometry()
    {
        using var host = new PlateUiHost(() => new BSize(1200, 800), () => 1, () => { }, _ => { });
        using var app = new PlateApp(host, () => { });

        StandardButton[] iconButtons =
        [
            app.OpenButton!,
            app.OpenFolderButton!,
            app.CloseButton!,
            app.PrintButton!,
            app.ScanButton!,
            app.GalleryButton!,
            app.UpFolderButton!,
            app.ZoomOutButton!,
            app.ZoomInButton!,
            app.ZoomResetButton!,
            app.ZoomFitButton!,
            app.NotesButton!,
            app.AboutButton!,
        ];

        foreach (StandardButton button in iconButtons)
        {
            var list = new BRenderList();
            button.IconPainter!(list, new BRect(0, 0, 16, 16), BColor.Black);
            Assert.NotEmpty(list.Commands);
        }
    }

    [Fact]
    public void Toolbar_Initial_Button_States()
    {
        using var host = new PlateUiHost(() => new BSize(1200, 800), () => 1, () => { }, _ => { });
        using var app = new PlateApp(host, () => { });

        Assert.True(app.OpenButton!.IsEnabled);
        Assert.True(app.OpenFolderButton!.IsEnabled);
        Assert.False(app.CloseButton!.IsEnabled);
        Assert.False(app.PrintButton!.IsEnabled);
        Assert.False(app.ScanButton!.IsEnabled);
        Assert.Equal(UiVisibility.Collapsed, app.GalleryButton!.Visibility);
        Assert.Equal(UiVisibility.Collapsed, app.UpFolderButton!.Visibility);
        Assert.True(app.ZoomOutButton!.IsEnabled);
        Assert.True(app.ZoomCombo!.IsEnabled);
        Assert.True(app.ZoomInButton!.IsEnabled);
        Assert.True(app.ZoomResetButton!.IsEnabled);
        Assert.False(app.ZoomFitButton!.IsEnabled); // Fit is only enabled for image view
        Assert.False(app.NotesButton!.IsEnabled); // No diagnostics initially
        Assert.True(app.AboutButton!.IsEnabled);

        // Verify frame rendering succeeds with toolbar items and vector icons
        BRenderList frame = app.RenderFrame();
        Assert.NotEmpty(frame.Commands);
    }

    [Fact]
    public void OpenButton_Invokes_RequestOpenFile_WhenProvided()
    {
        bool openFileRequested = false;
        using var host = new PlateUiHost(() => new BSize(1200, 800), () => 1, () => { }, _ => { });
        using var app = new PlateApp(host, () => { }, requestOpenFile: () => openFileRequested = true);

        app.OpenButton!.Click();

        Assert.True(openFileRequested);
    }

    [Fact]
    public void OpenFolderButton_Invokes_RequestOpenFolder_WhenProvided()
    {
        bool openFolderRequested = false;
        using var host = new PlateUiHost(() => new BSize(1200, 800), () => 1, () => { }, _ => { });
        using var app = new PlateApp(host, () => { }, requestOpenFolder: () => openFolderRequested = true);

        app.OpenFolderButton!.Click();

        Assert.True(openFolderRequested);
    }

    [Fact]
    public void PlateFileFormats_CreateAcceptExtensions_ProducesCommaSeparatedExtensions()
    {
        var formats = PlateFileFormats.CreateDefault();
        string accept = formats.CreateAcceptExtensions();

        Assert.Contains(".rtf", accept);
        Assert.Contains(".docx", accept);
        Assert.Contains(".html", accept);
        Assert.Contains(".md", accept);
        Assert.Contains(".png", accept);
        Assert.Contains(".jpg", accept);
        Assert.DoesNotContain("*", accept);
        Assert.DoesNotContain(";", accept);
    }

    [Fact]
    public void OpenFile_WithJpeg_Decodes_And_Renders()
    {
        Broiler.Graphics.Imaging.BImageCodecs.Use(new Broiler.Media.MediaCodecCatalog(
            Broiler.Media.Image.Managed.ManagedImageCodecs.CreateCodecs()));

        using var renderer = new Broiler.Graphics.Rendering.BImageRenderer();
        using var host = new PlateUiHost(
            () => new BSize(1200, 800),
            () => 1,
            () => { },
            _ => { },
            getRenderer: () => renderer);
        using var app = new PlateApp(host, () => { });

        using var bmp = new Broiler.Graphics.Imaging.BBitmap(200, 150);
        bmp.Clear(Broiler.Graphics.Color.BColor.Red);
        byte[] jpegBytes = bmp.Encode(Broiler.Media.Image.ImageEncodeFormat.Jpeg);

        bool opened = app.Open("test_image.jpg", jpegBytes);
        Assert.True(opened);

        var list = app.RenderFrame();
        Assert.NotNull(list);
    }

    [Fact]
    public void OpenButton_Uses_Open_Folder_Icon_And_Opens_File_Dialog()
    {
        using var host = new PlateUiHost(() => new BSize(1200, 800), () => 1, () => { }, _ => { });
        using var app = new PlateApp(host, () => { });
        app.RenderFrame();

        Assert.Equal((Action<BRenderList, BRect, BColor>)PlateIcons.OpenFile, app.OpenButton!.IconPainter);
        Assert.Equal((Action<BRenderList, BRect, BColor>)PlateIcons.OpenFolder, app.OpenFolderButton!.IconPainter);

        var openFileList = new BRenderList();
        PlateIcons.OpenFile(openFileList, new BRect(0, 0, 16, 16), BColor.Black);
        Assert.Equal(2, openFileList.Commands.Count);

        var openFolderList = new BRenderList();
        PlateIcons.OpenFolder(openFolderList, new BRect(0, 0, 16, 16), BColor.Black);
        Assert.True(openFolderList.Commands.Count > openFileList.Commands.Count);

        app.OpenButton.Click();
        Assert.IsType<StandardFileDialog>(app.Session.FocusedElement);
        Assert.Equal("Open file", app.LastAction);
    }

    [Fact]
    public void OpenFolderButton_Opens_Folder_Dialog()
    {
        using var host = new PlateUiHost(() => new BSize(1200, 800), () => 1, () => { }, _ => { });
        using var app = new PlateApp(host, () => { });
        app.RenderFrame();

        app.OpenFolderButton!.Click();
        Assert.IsType<PlateFolderDialog>(app.Session.FocusedElement);
        var dialog = Assert.IsType<StandardDialog>(app.Session.FocusedElement!.Parent);
        Assert.Equal("Open folder", dialog.Title);
    }

    [Fact]
    public void Toolbar_Icons_Stay_Inside_Bounds_And_Use_Supplied_Color()
    {
        using var host = new PlateUiHost(() => new BSize(1200, 800), () => 1, () => { }, _ => { });
        using var app = new PlateApp(host, () => { });

        var box = new BRect(24, 18, 16, 16);
        BColor ink = BColor.FromArgb(0xFF, 0x12, 0x34, 0x56);

        StandardButton[] iconButtons =
        [
            app.OpenButton!,
            app.OpenFolderButton!,
            app.CloseButton!,
            app.PrintButton!,
            app.ScanButton!,
            app.GalleryButton!,
            app.UpFolderButton!,
            app.ZoomOutButton!,
            app.ZoomInButton!,
            app.ZoomResetButton!,
            app.ZoomFitButton!,
            app.NotesButton!,
            app.AboutButton!,
        ];

        foreach (StandardButton button in iconButtons)
        {
            var list = new BRenderList();
            button.IconPainter!(list, box, ink);
            list.Validate();

            foreach (BRenderCommand command in list.Commands)
            {
                BRect rect = command switch
                {
                    BRenderCommand.FillRect c => c.Rect,
                    BRenderCommand.FillRoundedRect c => c.Rect,
                    BRenderCommand.StrokeRoundedRect c => c.Rect,
                    BRenderCommand.FillTriangle c => BRect.FromLTRB(
                        Math.Min(c.A.X, Math.Min(c.B.X, c.C.X)),
                        Math.Min(c.A.Y, Math.Min(c.B.Y, c.C.Y)),
                        Math.Max(c.A.X, Math.Max(c.B.X, c.C.X)),
                        Math.Max(c.A.Y, Math.Max(c.B.Y, c.C.Y))),
                    _ => box,
                };

                Assert.True(rect.Left >= box.Left - 0.01);
                Assert.True(rect.Top >= box.Top - 0.01);
                Assert.True(rect.Right <= box.Right + 0.01);
                Assert.True(rect.Bottom <= box.Bottom + 0.01);

                BColor color = command switch
                {
                    BRenderCommand.FillRect c => c.Color,
                    BRenderCommand.FillRoundedRect c => c.Color,
                    BRenderCommand.StrokeRoundedRect c => c.Color,
                    BRenderCommand.FillTriangle c => c.Color,
                    _ => ink,
                };

                Assert.Equal(ink, color);
            }
        }
    }
}
