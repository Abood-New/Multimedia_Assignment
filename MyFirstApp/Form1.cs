using Emgu.CV.CvEnum;
using System.Windows.Forms;
using System.Drawing.Imaging;
using AForge.Math;
using AForge.Imaging.Filters;
using OpenCvSharp.Extensions;
using OpenCvSharp;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MyFirstApp.Points;
using MyFirstApp.ColorSpaces;
namespace MyFirstApp
{
    public partial class Form1 : Form
    {
        private Mat originalImage;
        private Mat currentImage;

        float angleX = 0;
        float angleY = 0;
        bool dragging = false;
        System.Drawing.Point lastMouse;
        List<RenderPoint> renderedPoints =
            new List<RenderPoint>();
        ColorSpaceBase currentSpace;

        // Cube vertices
        //Point3D[] vertices =
        //{
        //    new Point3D(-1, -1, -1),
        //    new Point3D( 1, -1, -1),
        //    new Point3D( 1,  1, -1),
        //    new Point3D(-1,  1, -1),

        //    new Point3D(-1, -1,  1),
        //    new Point3D( 1, -1,  1),
        //    new Point3D( 1,  1,  1),
        //    new Point3D(-1,  1,  1)
        //};

        //// Cube edges
        //int[,] edges =
        //{
        //    {0,1}, {1,2}, {2,3}, {3,0},
        //    {4,5}, {5,6}, {6,7}, {7,4},
        //    {0,4}, {1,5}, {2,6}, {3,7}
        //};
        public Form1()
        {
            InitializeComponent();
            panel1.Paint += panel1_Paint;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.AllowDrop = true;
            cmbColorSpace.Items.Add("RGB");
            cmbColorSpace.Items.Add("HSV");
            cmbColorSpace.Items.Add("LAB");
            cmbColorSpace.Items.Add("YUV");
            cmbColorSpace.Items.Add("YCbCr");
            cmbColorSpace.Items.Add("CMYK");

            cmbColorSpace.SelectedIndex = 0;
            //panel1.Invalidate();
        }

        private Bitmap ToGrayscale(Bitmap original)
        {
            Bitmap gray = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color c = original.GetPixel(x, y);

                    int g = (int)(0.3 * c.R + 0.59 * c.G + 0.11 * c.B);

                    gray.SetPixel(x, y, Color.FromArgb(g, g, g));
                }
            }

            return gray;
        }

        private List<Color> ExtractPalette(Bitmap image)
        {
            HashSet<Color> uniqueColors = new HashSet<Color>();

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    uniqueColors.Add(image.GetPixel(x, y));
                }
            }

            return uniqueColors.ToList();
        }
        private Bitmap CreateIndexedImage(Bitmap grayImage, List<Color> palette)
        {
            Bitmap indexed = new Bitmap(
                grayImage.Width,
                grayImage.Height,
                PixelFormat.Format8bppIndexed
            );

            ColorPalette pal = indexed.Palette;

            for (int i = 0; i < palette.Count && i < 256; i++)
            {
                pal.Entries[i] = palette[i];
            }

            indexed.Palette = pal;

            BitmapData data = indexed.LockBits(
                new Rectangle(0, 0, indexed.Width, indexed.Height),
                ImageLockMode.WriteOnly,
                PixelFormat.Format8bppIndexed
            );

            int stride = data.Stride;

            unsafe
            {
                byte* ptr = (byte*)data.Scan0;

                for (int y = 0; y < grayImage.Height; y++)
                {
                    for (int x = 0; x < grayImage.Width; x++)
                    {
                        Color c = grayImage.GetPixel(x, y);

                        byte intensity = c.R;

                        ptr[y * stride + x] = intensity;
                    }
                }
            }

            indexed.UnlockBits(data);

            return indexed;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog of1 = new OpenFileDialog();
            of1.Title = "Select An Image";
            if (of1.ShowDialog() == DialogResult.OK)
            {
                LoadImage(of1.FileName);
            }
        }
        //private void updateImage()
        //{
        //    if (originalImage == null)
        //        return;

        //    //Cv2.Resize(
        //    //originalImage,
        //    //originalImage,
        //    //new OpenCvSharp.Size(800, 600));

        //    currentImage = originalImage.Clone();

        //    for (int y = 0; y < currentImage.Rows; y++)
        //    {
        //        for (int x = 0; x < currentImage.Cols; x++)
        //        {
        //            Vec3b pixel =
        //                currentImage.At<Vec3b>(y, x);

        //            int blue = pixel.Item0;
        //            int green = pixel.Item1;
        //            int red = pixel.Item2;

        //            if (!chkRed.Checked)
        //                red = 0;

        //            if (!chkGreen.Checked)
        //                green = 0;

        //            if (!chkBlue.Checked)
        //                blue = 0;

        //            red += trackChannel1.Value;
        //            green += trackChannel2.Value;
        //            blue += trackChannel3.Value;

        //            red = Math.Clamp(red, 0, 255);
        //            green = Math.Clamp(green, 0, 255);
        //            blue = Math.Clamp(blue, 0, 255);

        //            currentImage.Set(
        //                y,
        //                x,
        //                new Vec3b(
        //                    (byte)blue,
        //                    (byte)green,
        //                    (byte)red
        //                )
        //            );
        //        }
        //    }

        //    pictureBox1.Image =
        //        BitmapConverter.ToBitmap(currentImage);
        //}
        private void UpdateImage()
        {
            if (originalImage == null)
                return;

            Mat converted =
                ConvertToColorSpace(originalImage);

            for (int y = 0; y < converted.Rows; y++)
            {
                for (int x = 0; x < converted.Cols; x++)
                {
                    Vec3b pixel =
                        converted.At<Vec3b>(y, x);

                    int c1 = pixel.Item0;
                    int c2 = pixel.Item1;
                    int c3 = pixel.Item2;

                    if (!chkChannel1.Checked)
                        c1 = 0;

                    if (!chkChannel2.Checked)
                        c2 = 0;

                    if (!chkChannel3.Checked)
                        c3 = 0;

                    c1 += trackChannel1.Value;
                    c2 += trackChannel2.Value;
                    c3 += trackChannel3.Value;

                    c1 = Math.Clamp(c1, 0, 255);
                    c2 = Math.Clamp(c2, 0, 255);
                    c3 = Math.Clamp(c3, 0, 255);

                    converted.Set(
                        y,
                        x,
                        new Vec3b(
                            (byte)c1,
                            (byte)c2,
                            (byte)c3
                        )
                    );
                }
            }

            Mat result =
                ConvertBackToRGB(converted);

            pictureBox1.Image =
                BitmapConverter.ToBitmap(result);
        }

        private void UpdateSliderRanges()
        {
            switch (cmbColorSpace.Text)
            {
                case "HSV":

                    trackChannel1.Minimum = -179;
                    trackChannel1.Maximum = 179;

                    break;

                default:

                    trackChannel1.Minimum = -255;
                    trackChannel1.Maximum = 255;

                    break;
            }
        }

        private void slidersChanged(object sender, EventArgs e)
        {
            UpdateImage();
        }

        private void channelsChanged(object sender, EventArgs e)
        {
            UpdateImage();
        }

        private void UpdateChannelLabels()
        {
            switch (cmbColorSpace.Text)
            {
                case "RGB":
                    lblChannel1.Text = "Red";
                    chkChannel1.Text = "Red";
                    lblChannel2.Text = "Green";
                    chkChannel2.Text = "Green";
                    lblChannel3.Text = "Blue";
                    chkChannel3.Text = "Blue";
                    break;

                case "HSV":
                    lblChannel1.Text = "Hue";
                    chkChannel1.Text = "Hue";
                    lblChannel2.Text = "Saturation";
                    chkChannel2.Text = "Saturation";
                    lblChannel3.Text = "Value";
                    chkChannel3.Text = "Value";
                    break;

                case "LAB":
                    lblChannel1.Text = "Lightness";
                    chkChannel1.Text = "Lightness";
                    lblChannel2.Text = "A";
                    chkChannel2.Text = "A";
                    lblChannel3.Text = "B";
                    chkChannel3.Text = "B";
                    break;

                case "YUV":
                    lblChannel1.Text = "Y";
                    chkChannel1.Text = "Y";
                    lblChannel2.Text = "U";
                    chkChannel2.Text = "U";
                    lblChannel3.Text = "V";
                    chkChannel3.Text = "V";
                    break;

                case "YCbCr":
                    lblChannel1.Text = "Y";
                    chkChannel1.Text = "Y";
                    lblChannel2.Text = "Cb";
                    chkChannel2.Text = "Cb";
                    lblChannel3.Text = "Cr";
                    chkChannel3.Text = "Cr";
                    break;
            }
        }
        private Mat ConvertToColorSpace(Mat src)
        {
            Mat converted = new Mat();

            switch (cmbColorSpace.Text)
            {
                case "RGB":
                    converted = src.Clone();
                    break;

                case "HSV":
                    Cv2.CvtColor(
                        src,
                        converted,
                        ColorConversionCodes.BGR2HSV);
                    break;

                case "LAB":
                    Cv2.CvtColor(
                        src,
                        converted,
                        ColorConversionCodes.BGR2Lab);
                    break;

                case "YUV":
                    Cv2.CvtColor(
                        src,
                        converted,
                        ColorConversionCodes.BGR2YUV);
                    break;

                case "YCbCr":
                    Cv2.CvtColor(
                        src,
                        converted,
                        ColorConversionCodes.BGR2YCrCb);
                    break;
            }

            return converted;
        }
        private Mat ConvertBackToRGB(Mat src)
        {
            Mat output = new Mat();

            switch (cmbColorSpace.Text)
            {
                case "RGB":
                    output = src.Clone();
                    break;

                case "HSV":
                    Cv2.CvtColor(
                        src,
                        output,
                        ColorConversionCodes.HSV2BGR);
                    break;

                case "LAB":
                    Cv2.CvtColor(
                        src,
                        output,
                        ColorConversionCodes.Lab2BGR);
                    break;

                case "YUV":
                    Cv2.CvtColor(
                        src,
                        output,
                        ColorConversionCodes.YUV2BGR);
                    break;

                case "YCbCr":
                    Cv2.CvtColor(
                        src,
                        output,
                        ColorConversionCodes.YCrCb2BGR);
                    break;
            }

            return output;
        }

        private void pictureBox1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
        }

        private void pictureBox1_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

            LoadImage(files[0]);
        }

        private void LoadImage(string path)
        {
            originalImage = Cv2.ImRead(path);
            currentImage = originalImage.Clone();
            pictureBox1.Image = BitmapConverter.ToBitmap(currentImage);
        }

        private void cmbColorSpace_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateChannelLabels();

            UpdateSliderRanges();

            UpdateImage();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics gr = e.Graphics;

            gr.Clear(Color.Black);

            LoadColorSpace();

            renderer(gr);

            // RGB Sample Points
            //List<ColorPoint> points = new List<ColorPoint>();

            //for (int r = 0; r <= 255; r += 32)
            //{
            //    for (int g = 0; g <= 255; g += 32)
            //    {
            //        for (int b = 0; b <= 255; b += 32)
            //        {
            //            float x = (r / 255f) * 2f - 1f;
            //            float y = (g / 255f) * 2f - 1f;
            //            float z = (b / 255f) * 2f - 1f;

            //            points.Add(new ColorPoint(x, y, z,
            //                Color.FromArgb(r, g, b)));
            //        }
            //    }
            //}

            //HSV Sample Point
            //List<HSVPoint> points = new List<HSVPoint>();

            //for (float h = 0; h < 360; h += 10)
            //{
            //    for (float s = 0; s <= 1; s += 0.1f)
            //    {
            //        for (float v = 0; v <= 1; v += 0.1f)
            //        {
            //            float angle =
            //                h * (float)Math.PI / 180f;

            //            float radius = s * v;

            //            float x =
            //                radius * (float)Math.Cos(angle);

            //            float z =
            //                radius * (float)Math.Sin(angle);

            //            float y =
            //                v * 2f - 1f;

            //            Color color =
            //                HSVtoRGB(h, s, v);

            //            points.Add(
            //                new HSVPoint(
            //                    x,
            //                    y,
            //                    z,
            //                    h,
            //                    s,
            //                    v,
            //                    color));
            //        }
            //    }
            //}
            //// YCbCr Sample Point
            //List<YCbCrPoint> points = new List<YCbCrPoint>();

            //for (float y = 0; y <= 255; y += 16)
            //{
            //    for (float cb = 0; cb <= 255; cb += 16)
            //    {
            //        for (float cr = 0; cr <= 255; cr += 16)
            //        {
            //            float r =
            //                y +
            //                1.402f * (cr - 128f);

            //            float g =
            //                y
            //                - 0.344136f * (cb - 128f)
            //                - 0.714136f * (cr - 128f);

            //            float b =
            //                y +
            //                1.772f * (cb - 128f);

            //            // VALIDATION

            //            if (r < 0 || r > 255 ||
            //                g < 0 || g > 255 ||
            //                b < 0 || b > 255)
            //            {
            //                continue;
            //            }

            //            Color color =
            //                Color.FromArgb(
            //                    (int)r,
            //                    (int)g,
            //                    (int)b);

            //            // 3D MAPPING

            //            float x =
            //                (cr - 128f) / 128f;

            //            float yy =
            //                (y / 255f) * 2f - 1f;

            //            float z =
            //                (cb - 128f) / 128f;

            //            points.Add(
            //                new YCbCrPoint(
            //                    x,
            //                    yy,
            //                    z,
            //                    y,
            //                    cb,
            //                    cr,
            //                    color));
            //        }
            //    }
            //}
            // LAB Sample Points
            //List<LABPoint> points = new List<LABPoint>();
            //for (float l = 0; l <= 100; l += 5)
            //{
            //    for (float h = 0; h < 360; h += 10)
            //    {
            //        float maxChroma =
            //        100f *
            //        (1f - Math.Abs(l - 50f) / 50f);
            //        for (float c = 0; c <= maxChroma; c += 5)
            //        {

            //            float angle =
            //                h * (float)Math.PI / 180f;

            //            float x =
            //                c * (float)Math.Cos(angle);

            //            float z =
            //                c * (float)Math.Sin(angle);

            //            float y =
            //                (l / 100f) * 2f - 1f;

            //            // Convert LCh -> LAB

            //            float a =
            //                c * (float)Math.Cos(angle);

            //            float b =
            //                c * (float)Math.Sin(angle);

            //            float r, g, bb;

            //            bool valid =
            //                LABtoRGB(
            //                    l,
            //                    a,
            //                    b,
            //                    out r,
            //                    out g,
            //                    out bb);

            //            if (!valid)
            //                continue;

            //            Color color =
            //                Color.FromArgb(
            //                    (int)(r * 255),
            //                    (int)(g * 255),
            //                    (int)(bb * 255));

            //            points.Add(
            //                new LABPoint(
            //                    x / 100f,
            //                    y,
            //                    z / 100f,
            //                    l,
            //                    a,
            //                    b,
            //                    color));
            //        }
            //    }
            //}
            // CMYK Sample Points
            //List<CMYKPoint> points = new List<CMYKPoint>();
            //for (float c = 0; c <= 1; c += 0.1f)
            //{
            //    for (float m = 0; m <= 1; m += 0.1f)
            //    {
            //        for (float y = 0; y <= 1; y += 0.1f)
            //        {
            //            for (float k = 0; k <= 1; k += 0.2f)
            //            {
            //                Color color =
            //                    CMYKtoRGB(
            //                        c,
            //                        m,
            //                        y,
            //                        k);

            //                // 3D MAPPING

            //                float x =
            //                    c * 2f - 1f;

            //                float yy =
            //                    k * 2f - 1f;

            //                float z =
            //                    m * 2f - 1f;

            //                // Compress shape based on yellow

            //                float scale =
            //                    1f - y * 0.3f;

            //                x *= scale;
            //                z *= scale;


            //                points.Add(
            //                    new CMYKPoint(
            //                        x,
            //                        yy,
            //                        z,
            //                        c,
            //                        m,
            //                        y,
            //                        k,
            //                        color));
            //            }
            //        }
            //    }
            //}

            
        }
        private void LoadColorSpace()
        {
            switch (cmbColorSpace.Text)
            {
                case "RGB":
                    currentSpace =
                        new RGBColorSpace();
                    break;

                case "HSV":
                    currentSpace =
                        new HSVColorSpace();
                    break;

                case "LAB":
                    currentSpace =
                        new LABColorSpace();
                    break;
                case "CMYK":
                    currentSpace = new CMYKColorSpace();
                    break;
                case "YCbCr":
                    currentSpace = new YCbCrColorSpace();
                    break;
            }

            currentSpace.Generate();

            panel1.Invalidate();
        }
        private void renderer( Graphics gr)
        {
            renderedPoints.Clear();

            foreach (var p in currentSpace.Points)
            {
                Point3D rotated = RotateX(
                    new Point3D(p.X, p.Y, p.Z),
                    angleX);

                rotated = RotateY(rotated, angleY);

                PointF screen = Project(rotated, panel1.Width, panel1.Height);

                renderedPoints.Add(
       new RenderPoint(
           screen,
           rotated.Z,
           p));

                using (Brush brush =
           new SolidBrush(p.Color))
                {
                    gr.FillRectangle(
                        brush,
                        screen.X,
                        screen.Y,
                        5,
                        5);
                }
            }
            //foreach (var p in currentSpace.Points)
            //{
            //    Point3D rotated =
            //        RotateX(
            //            new Point3D(
            //                p.X,
            //                p.Y,
            //                p.Z),
            //            angleX);

            //    rotated =
            //        RotateY(
            //            rotated,
            //            angleY);

            //    PointF screen =
            //        Project(
            //            rotated,
            //            panel1.Width,
            //            panel1.Height);

            //    using (Brush brush =
            //        new SolidBrush(p.Color))
            //    {
            //        gr.FillRectangle(
            //            brush,
            //            screen.X,
            //            screen.Y,
            //            5,
            //            5);
            //    }
            //}
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            dragging = true;
            lastMouse = e.Location;
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!dragging)
                return;

            int dx = e.X - lastMouse.X;
            int dy = e.Y - lastMouse.Y;

            angleY += dx * 0.01f;
            angleX += dy * 0.01f;

            lastMouse = e.Location;

            panel1.Invalidate();
        }

        //Color HSVtoRGB(float h, float s, float v)
        //{
        //    float c = v * s;
        //    float x = c * (1 - Math.Abs((h / 60f) % 2 - 1));
        //    float m = v - c;

        //    float r = 0;
        //    float g = 0;
        //    float b = 0;

        //    if (h < 60)
        //    {
        //        r = c; g = x; b = 0;
        //    }
        //    else if (h < 120)
        //    {
        //        r = x; g = c; b = 0;
        //    }
        //    else if (h < 180)
        //    {
        //        r = 0; g = c; b = x;
        //    }
        //    else if (h < 240)
        //    {
        //        r = 0; g = x; b = c;
        //    }
        //    else if (h < 300)
        //    {
        //        r = x; g = 0; b = c;
        //    }
        //    else
        //    {
        //        r = c; g = 0; b = x;
        //    }

        //    int R = (int)((r + m) * 255);
        //    int G = (int)((g + m) * 255);
        //    int B = (int)((b + m) * 255);

        //    return Color.FromArgb(R, G, B);
        //}
        //Color CMYKtoRGB(
        //float c,
        //float m,
        //float y,
        //float k)
        //{
        //    int r =
        //        (int)(255 *
        //        (1 - c) *
        //        (1 - k));

        //    int g =
        //        (int)(255 *
        //        (1 - m) *
        //        (1 - k));

        //    int b =
        //        (int)(255 *
        //        (1 - y) *
        //        (1 - k));

        //    return Color.FromArgb(r, g, b);
        //}
        //Color LABtoRGB(float l, float a, float b)
        //{
        //    float y = (l + 16f) / 116f;
        //    float x = a / 500f + y;
        //    float z = y - b / 200f;

        //    x = PivotXYZ(x) * 95.047f;
        //    y = PivotXYZ(y) * 100.000f;
        //    z = PivotXYZ(z) * 108.883f;

        //    x /= 100f;
        //    y /= 100f;
        //    z /= 100f;

        //    float r =
        //        x * 3.2406f +
        //        y * -1.5372f +
        //        z * -0.4986f;

        //    float g =
        //        x * -0.9689f +
        //        y * 1.8758f +
        //        z * 0.0415f;

        //    float bb =
        //        x * 0.0557f +
        //        y * -0.2040f +
        //        z * 1.0570f;

        //    r = PivotRGB(r);
        //    g = PivotRGB(g);
        //    bb = PivotRGB(bb);

        //    int R =
        //        Clamp((int)(r * 255));

        //    int G =
        //        Clamp((int)(g * 255));

        //    int B =
        //        Clamp((int)(bb * 255));

        //    return Color.FromArgb(R, G, B);
        //}
        //bool LABtoRGB(
        //float l,
        //float a,
        //float b,
        //out float r,
        //out float g,
        //out float bb)
        //{
        //    float y = (l + 16f) / 116f;
        //    float x = a / 500f + y;
        //    float z = y - b / 200f;

        //    x = PivotXYZ(x) * 95.047f;
        //    y = PivotXYZ(y) * 100.000f;
        //    z = PivotXYZ(z) * 108.883f;

        //    x /= 100f;
        //    y /= 100f;
        //    z /= 100f;

        //    r =
        //        x * 3.2406f +
        //        y * -1.5372f +
        //        z * -0.4986f;

        //    g =
        //        x * -0.9689f +
        //        y * 1.8758f +
        //        z * 0.0415f;

        //    bb =
        //        x * 0.0557f +
        //        y * -0.2040f +
        //        z * 1.0570f;

        //    r = PivotRGB(r);
        //    g = PivotRGB(g);
        //    bb = PivotRGB(bb);

        //    // VALIDATION HERE

        //    if (r < 0 || r > 1 ||
        //        g < 0 || g > 1 ||
        //        bb < 0 || bb > 1)
        //    {
        //        return false;
        //    }

        //    return true;
        //}
        //    float PivotXYZ(float n)
        //{
        //    float cube = n * n * n;

        //    return cube > 0.008856f
        //        ? cube
        //        : (n - 16f / 116f) / 7.787f;
        //}

        //float PivotRGB(float n)
        //{
        //    return n > 0.0031308f
        //        ? 1.055f *
        //          (float)Math.Pow(n, 1f / 2.4f)
        //          - 0.055f
        //        : 12.92f * n;
        //}

        //int Clamp(int v)
        //{
        //    if (v < 0) return 0;
        //    if (v > 255) return 255;
        //    return v;
        //}

        Point3D RotateX(Point3D p, float angle)
        {
            float cos = (float)Math.Cos(angle);
            float sin = (float)Math.Sin(angle);

            float y = p.Y * cos - p.Z * sin;
            float z = p.Y * sin + p.Z * cos;

            return new Point3D(p.X, y, z);
        }

        Point3D RotateY(Point3D p, float angle)
        {
            float cos = (float)Math.Cos(angle);
            float sin = (float)Math.Sin(angle);

            float x = p.X * cos + p.Z * sin;
            float z = -p.X * sin + p.Z * cos;

            return new Point3D(x, p.Y, z);
        }

        PointF Project(Point3D p,
               int width,
               int height)
        {
            float distance = 4;

            float factor =
                300 / (distance + p.Z);

            float x =
                p.X * factor + width / 2;

            float y =
                -p.Y * factor + height / 2;

            return new PointF(x, y);
        }

        private void panel1_MouseClick(object sender, MouseEventArgs e)
        {
            RenderPoint closest = null;

            float minDistance = float.MaxValue;

            foreach (var p in renderedPoints)
            {
                float dx = p.Screen.X - e.X;
                float dy = p.Screen.Y - e.Y;

                float dist = dx * dx + dy * dy;

                if (dist < minDistance && p.Depth > -10)
                {
                    minDistance = dist;
                    closest = p;
                }
            }

            if (closest != null)
            {
                BasePoint point = closest.Point;

                labelRGB.Text = point.GetInfo();

                panel1.BackColor = point.Color;
            }
        }
    }
    //class Point3D
    //{
    //    public float X;
    //    public float Y;
    //    public float Z;

    //    public Point3D(float x, float y, float z)
    //    {
    //        X = x;
    //        Y = y;
    //        Z = z;
    //    }
    //}
    struct Point3D
{
    public float X;
    public float Y;
    public float Z;

    public Point3D(
        float x,
        float y,
        float z)
    {
        X = x;
        Y = y;
        Z = z;
    }
}
    class ColorPoint
    {
        public float X;
        public float Y;
        public float Z;

        public Color Color;

        public ColorPoint(float x, float y, float z, Color c)
        {
            X = x;
            Y = y;
            Z = z;
            Color = c;
        }
    }

    //class HSVPoint
    //{
    //    public float X;
    //    public float Y;
    //    public float Z;

    //    public float H;
    //    public float S;
    //    public float V;

    //    public Color Color;

    //    public HSVPoint(
    //        float x,
    //        float y,
    //        float z,
    //        float h,
    //        float s,
    //        float v,
    //        Color color)
    //    {
    //        X = x;
    //        Y = y;
    //        Z = z;

    //        H = h;
    //        S = s;
    //        V = v;

    //        Color = color;
    //    }
    //}
    //class LABPoint
    //{
    //    public float X;
    //    public float Y;
    //    public float Z;

    //    public float L;
    //    public float A;
    //    public float B;

    //    public Color Color;

    //    public LABPoint(
    //        float x,
    //        float y,
    //        float z,
    //        float l,
    //        float a,
    //        float b,
    //        Color color)
    //    {
    //        X = x;
    //        Y = y;
    //        Z = z;

    //        L = l;
    //        A = a;
    //        B = b;

    //        Color = color;
    //    }
    //}
    //public class YCbCrPoint
    //{
    //    public float X;
    //    public float Y;
    //    public float Z;

    //    public float Luma;
    //    public float Cb;
    //    public float Cr;

    //    public Color Color;

    //    public YCbCrPoint(
    //        float x,
    //        float y,
    //        float z,
    //        float luma,
    //        float cb,
    //        float cr,
    //        Color color)
    //    {
    //        X = x;
    //        Y = y;
    //        Z = z;

    //        Luma = luma;
    //        Cb = cb;
    //        Cr = cr;

    //        Color = color;
    //    }
    //}
    //class CMYKPoint
    //{
    //    public float X;
    //    public float Y;
    //    public float Z;

    //    public float C;
    //    public float M;
    //    public float YK;
    //    public float K;

    //    public Color Color;

    //    public CMYKPoint(
    //        float x,
    //        float y,
    //        float z,
    //        float c,
    //        float m,
    //        float yk,
    //        float k,
    //        Color color)
    //    {
    //        X = x;
    //        Y = y;
    //        Z = z;

    //        C = c;
    //        M = m;
    //        YK = yk;
    //        K = k;

    //        Color = color;
    //    }
    //}
    //class RenderPoint
    //{
    //    public PointF Screen;
    //    public Color Color;
    //    public float Depth;

    //    public RenderPoint(
    //        PointF screen,
    //        Color color,
    //        float depth)
    //    {
    //        Screen = screen;
    //        Color = color;
    //        Depth = depth;
    //    }
    //}
    class RenderPoint
    {
        public PointF Screen;
        public float Depth;

        public BasePoint Point;

        public RenderPoint(
            PointF screen,
            float depth,
            BasePoint point)
        {
            Screen = screen;
            Depth = depth;
            Point = point;
        }
    }
}
