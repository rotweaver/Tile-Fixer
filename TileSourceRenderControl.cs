using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TileUnfucker;

public enum TileRenderState
{
    ImportPreview,
    ExportPreview
}

public partial class TileSourceRenderControl : UserControl
{
    public const int BackgroundTileSize = 8;



    public TileSourceRenderControl()
    {
        InitializeComponent();
    }

    private int _tileWidth = 32;
    private int _tileHeight = 32;
    private int _tileBorderX = 2;
    private int _tileBorderY = 2;
    private int _tileOffsetX = 2;
    private int _tileOffsetY = 2;

    private int _exportWidth = 2;

    private TileRenderState _renderState = TileRenderState.ImportPreview;

    private Bitmap? _sourceBitmap = null;

    private bool _clearTile0 = false;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Bitmap? SourceImage
    {
        get => _sourceBitmap;
        set
        {
            if (_sourceBitmap != value)
            {
                Invalidate();
            }
            _sourceBitmap = value;

            if (value is not null)
            {
                Width = value.Width;
                Height = value.Height;
            }
        }
    }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int TileWidth
    {
        get => _tileWidth;
        set
        {
            if (value != _tileWidth)
                Invalidate();
            _tileWidth = value;
        }
    }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int TileHeight
    {
        get => _tileHeight;
        set
        {
            if (value != _tileHeight)
                Invalidate();
            _tileHeight = value;
        }
    }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int TileOffsetX
    {
        get => _tileOffsetX;
        set
        {
            if (value != _tileOffsetX)
                Invalidate();
            _tileOffsetX = value;
        }
    }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int TileOffsetY
    {
        get => _tileOffsetY;
        set
        {
            if (value != _tileOffsetY)
                Invalidate();
            _tileOffsetY = value;
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int TileBorderX
    {
        get => _tileBorderX;
        set
        {
            if (value != _tileBorderX)
                Invalidate();
            _tileBorderX = value;
        }
    }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int TileBorderY
    {
        get => _tileBorderY;
        set
        {
            if (value != _tileBorderY)
                Invalidate();
            _tileBorderY = value;
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public TileRenderState RenderState
    {
        get => _renderState;
        set
        {
            if (_renderState != value)
                Invalidate();
            _renderState = value;
        }
    }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int ExportWidth
    {
        get => _exportWidth;
        set
        {
            if (_exportWidth != value)
                Invalidate();
            _exportWidth = value;
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ClearTile0
    {
        get => _clearTile0;
        set
        {
            if (_clearTile0 != value)
                Invalidate();

            _clearTile0 = value;
        }
    }


    public void Export(string filepath)
    {

        VirtualTileWidth = (_tileWidth + (_tileBorderX * 2));
        VirtualTileHeight = (_tileHeight + (_tileBorderY * 2));

        int virtualSizeWidth = (_sourceBitmap.Width / VirtualTileWidth);
        int virtualSizeHeight = (_sourceBitmap.Height / VirtualTileHeight);
        int tileCount = virtualSizeWidth * virtualSizeWidth;

        using Bitmap export = new Bitmap(_exportWidth * _tileWidth, (tileCount / _exportWidth) * _tileHeight);
        using Graphics g = Graphics.FromImage(export);

        for (var y = 0; y < virtualSizeHeight; y++)
        {
            for (var x = 0; x < virtualSizeWidth; x++)
            {
                Rectangle srcRect = new Rectangle((x * VirtualTileWidth) + _tileOffsetX, (y * VirtualTileHeight) + _tileOffsetY, _tileWidth, _tileHeight);

                int tileIndex = (y * virtualSizeWidth) + x; // Convert to 1D coords

                if (tileIndex == 0 && _clearTile0)
                    continue;

                // Expand into new 2D space
                int dstTileX = tileIndex % _exportWidth;
                int dstTileY = tileIndex / _exportWidth;

                Rectangle dstRect = new Rectangle(dstTileX * _tileWidth, dstTileY * _tileHeight, _tileWidth, _tileHeight);

                g.DrawImage(_sourceBitmap, dstRect, srcRect, GraphicsUnit.Pixel);
            }
        }


        export.Save(filepath, System.Drawing.Imaging.ImageFormat.Png);


    }

    public int VirtualTileWidth { get; private set; } = 0;
    public int VirtualTileHeight { get; private set; } = 0;

    private void TileSourceRenderControl_Paint(object sender, PaintEventArgs e)
    {
        e.Graphics.Clear(Color.FromArgb(0xFF, 0xB2, 0xB2, 0xB2));

        var dark_gray = Color.FromArgb(0xFF, 0x83, 0x83, 0x83);

        // Paint background
        var clientRectWidth = (ClientSize.Width / BackgroundTileSize) + 1;
        var clientRectHeight = (ClientSize.Height / BackgroundTileSize) + 1;

        Rectangle[] rects = new Rectangle[(clientRectHeight * clientRectWidth) / 2]; // checkboard so only half can be drawn

        int rectIndex = 0;
        for (var y = 0; y < clientRectHeight; y++)
        {
            var evenY = (y & 0b1) == 0;

            for (var x = 0; x < clientRectWidth; x++)
            {
                var evenX = (x & 0b1) == 0;

                if (evenY == evenX)
                    continue;

                rects[rectIndex++] = new Rectangle(x * BackgroundTileSize, y * BackgroundTileSize, BackgroundTileSize, BackgroundTileSize);
                // Only checkboard even/odd combinations

            }
        }


        using Brush temp = new SolidBrush(dark_gray);
        e.Graphics.FillRectangles(temp, rects);

        if (_sourceBitmap is null)
            return;

        VirtualTileWidth = (_tileWidth + (_tileBorderX * 2));
        VirtualTileHeight = (_tileHeight + (_tileBorderY * 2));

        int virtualSizeWidth = (_sourceBitmap.Width / VirtualTileWidth);
        int virtualSizeHeight = (_sourceBitmap.Height / VirtualTileHeight);

        int tileCount = virtualSizeWidth * virtualSizeWidth;

        if (_renderState == TileRenderState.ImportPreview)
        {

            e.Graphics.DrawImage(_sourceBitmap, 0, 0);



            var tileId = 0;
            Rectangle[] tileOutlineRects = new Rectangle[virtualSizeWidth * virtualSizeHeight];
            for (var y = 0; y < virtualSizeHeight; y++)
            {
                for (var x = 0; x < virtualSizeWidth; x++)
                {
                    tileOutlineRects[tileId++] = new Rectangle((x * VirtualTileWidth) + _tileOffsetX, (y * VirtualTileHeight) + _tileOffsetY, _tileWidth, _tileHeight);
                }
            }

            e.Graphics.DrawRectangles(Pens.White, tileOutlineRects);

        }
        else if (_renderState == TileRenderState.ExportPreview)
        {
            for (var y = 0; y < virtualSizeHeight; y++)
            {
                for (var x = 0; x < virtualSizeWidth; x++)
                {
                    Rectangle srcRect = new Rectangle((x * VirtualTileWidth) + _tileOffsetX, (y * VirtualTileHeight) + _tileOffsetY, _tileWidth, _tileHeight);

                    int tileIndex = (y * virtualSizeWidth) + x; // Convert to 1D coords

                    if (tileIndex == 0 && _clearTile0)
                        continue;

                    // Expand into new 2D space
                    int dstTileX = tileIndex % _exportWidth;
                    int dstTileY = tileIndex / _exportWidth;

                    Rectangle dstRect = new Rectangle(dstTileX * _tileWidth, dstTileY * _tileHeight, _tileWidth, _tileHeight);

                    e.Graphics.DrawImage(_sourceBitmap, dstRect, srcRect, GraphicsUnit.Pixel);
                    
                }
            }
        }
        else
            throw new NotImplementedException(); // todo

    }

}
