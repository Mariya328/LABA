using System;
using Lab2.Abstract;
using Lab2.Enums;

namespace Lab2.Shapes
{
    public class RasterImage : GraphicObject
    {
        // Приватные поля
        private int width;
        private int height;
        private string filePath;
        private int bitDepth;
        private double dpi;
        private InterpolationMode interpolationMode;

        // Публичные свойства
        public int Width
        {
            get { return width; }
            private set { width = value > 0 ? value : 1; }
        }

        public int Height
        {
            get { return height; }
            private set { height = value > 0 ? value : 1; }
        }

        public string FilePath
        {
            get { return filePath; }
            set { filePath = value; }
        }

        public int BitDepth
        {
            get { return bitDepth; }
            set { bitDepth = value >= 1 && value <= 64 ? value : 24; }
        }

        public double DPI
        {
            get { return dpi; }
            set { dpi = value > 0 ? value : 72; }
        }

        public InterpolationMode Interpolation
        {
            get { return interpolationMode; }
            set { interpolationMode = value; }
        }

        public long PixelCount
        {
            get { return (long)width * height; }
        }

        // Конструктор
        public RasterImage(double x, double y, int width, int height, string filePath,
                          string name = "RasterImage", string color = "RGB")
            : base(x, y, name, color)
        {
            this.width = width;
            this.height = height;
            this.filePath = filePath;
            this.bitDepth = 24;
            this.dpi = 72;
            this.interpolationMode = InterpolationMode.Bilinear;
        }

        public override void Scale(double factor)
        {
            int oldWidth = width;
            int oldHeight = height;

            // Вызываем базовый метод для масштабирования позиции
            base.Scale(factor);

            // Масштабируем размеры изображения
            int newWidth = (int)Math.Round(width * factor);
            int newHeight = (int)Math.Round(height * factor);

            Console.WriteLine($"[РАСТР] Масштабирование изображения '{Name}' с коэффициентом {factor:F2}");
            Console.WriteLine($"  Старый размер: {oldWidth}×{oldHeight}");
            Console.WriteLine($"  Новый размер: {newWidth}×{newHeight}");

            double qualityLoss = CalculateQualityLoss(factor);
            Console.WriteLine($"  Потеря качества: {qualityLoss:F1}%");

            Console.WriteLine($"  Метод интерполяции: {interpolationMode}");

            switch (interpolationMode)
            {
                case InterpolationMode.NearestNeighbor:
                    Console.WriteLine("Ближайший сосед: быстро, но появляются пиксели (лестничный эффект)");
                    break;
                case InterpolationMode.Bilinear:
                    Console.WriteLine("Билинейная: среднее качество, небольшое размытие");
                    break;
                case InterpolationMode.Bicubic:
                    Console.WriteLine("Бикубическая: хорошее качество, но медленнее");
                    break;
                case InterpolationMode.Lanczos:
                    Console.WriteLine("Ланцоша: отличное качество, но очень медленно");
                    break;
            }

            if (factor > 1)
            {
                Console.WriteLine($"  • Увеличение: создано {(newWidth * newHeight) - (oldWidth * oldHeight)} новых пикселей (интерполяция)");
            }
            else if (factor < 1)
            {
                long lostPixels = (oldWidth * oldHeight) - (newWidth * newHeight);
                Console.WriteLine($"Уменьшение: потеряно {lostPixels} пикселей (безвозвратная потеря данных)");
            }

            // Применяем новые размеры
            width = newWidth;
            height = newHeight;
        }

        // Переопределение метода отрисовки
        public override void Draw()
        {
            Console.WriteLine($"\n ОТРИСОВКА РАСТРОВОГО ИЗОБРАЖЕНИЯ: {Name}");
            Console.WriteLine($"  Позиция: ({X:F2}, {Y:F2})");
            Console.WriteLine($"  Размер: {width}×{height} пикселей");
            Console.WriteLine($"  Файл: {filePath}");
            Console.WriteLine($"  Глубина цвета: {bitDepth} бит ({Math.Pow(2, bitDepth)} цветов)");
            Console.WriteLine($"  DPI: {dpi}");
            Console.WriteLine($"  Всего пикселей: {PixelCount:N0}");

            double memorySizeMB = (width * height * bitDepth) / (8.0 * 1024 * 1024);
            Console.WriteLine($"  Размер в памяти: {memorySizeMB:F2} МБ");

            Console.WriteLine($"Отрисовка с методом интерполяции: {interpolationMode}");

            if (interpolationMode == InterpolationMode.NearestNeighbor)
            {
                Console.WriteLine("Результат: пикселизированное изображение");
            }
            else if (interpolationMode == InterpolationMode.Bilinear)
            {
                Console.WriteLine("Результат: гладкое, но немного размытое");
            }
            else if (interpolationMode == InterpolationMode.Bicubic)
            {
                Console.WriteLine("Результат: четкое изображение с хорошей детализацией");
            }
            else if (interpolationMode == InterpolationMode.Lanczos)
            {
                Console.WriteLine("Результат: максимально четкое изображение");
            }
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $", растровое изображение {width}×{height}, {filePath}";
        }


        public void ChangeResolution(int newWidth, int newHeight)
        {
            Console.WriteLine($"Изменение разрешения {Name}: {width}×{height} → {newWidth}×{newHeight}");

            if (newWidth < width || newHeight < height)
            {
                Console.WriteLine("Уменьшение разрешения приведет к потере данных!");
            }
            else if (newWidth > width || newHeight > height)
            {
                Console.WriteLine("Увеличение разрешения потребует интерполяции");
            }

            width = newWidth;
            height = newHeight;
        }

        public void SetInterpolationMode(InterpolationMode mode)
        {
            interpolationMode = mode;
            Console.WriteLine($"Метод интерполяции изменен на: {mode}");
        }

        public void SaveAs(string newFilePath)
        {
            Console.WriteLine($"Сохранение изображения в файл: {newFilePath}");
            Console.WriteLine($"Формат определяется по расширению");
            Console.WriteLine($"Возможно сжатие с потерями (JPEG) или без потерь (PNG)");
        }


        private double CalculateQualityLoss(double factor)
        {
            if (Math.Abs(factor - 1.0) < 0.01) return 0;


            double loss;
            if (factor < 1)
            {

                loss = (1 - factor) * 100 * 0.7;
            }
            else
            {

                loss = (factor - 1) * 100 * 0.5;
            }

            switch (interpolationMode)
            {
                case InterpolationMode.NearestNeighbor:
                    loss *= 1.5;
                    break;
                case InterpolationMode.Bilinear:
                    loss *= 1.0;
                    break;
                case InterpolationMode.Bicubic:
                    loss *= 0.7;
                    break;
                case InterpolationMode.Lanczos:
                    loss *= 0.5;
                    break;
            }

            return Math.Min(loss, 95); // Не больше 95%
        }
    }
}