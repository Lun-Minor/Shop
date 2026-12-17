using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace Shop.Helpers
{
    public static class ImageHelper
    {
        private static BitmapImage _placeholder;


        public static string ImagesDirectory => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

        /// <summary>
        /// картинка заглушка, если нет файла
        /// </summary>
        public static BitmapImage Placeholder
        {
            get
            {
                if (_placeholder == null)
                {
                    _placeholder = new BitmapImage(new Uri("pack://application:,,,/Resources/picture.png"));
                    _placeholder.Freeze();
                }
                return _placeholder;
            }
        }


        /// <summary>
        /// Загрузка фото товара по имени файла из папки Images
        /// </summary>
        /// <param name="fileName">имя файла из БД</param>
        /// <returns>фото товара или заглушка, если файла нет или он не открылся</returns>
        public static BitmapImage Load(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return Placeholder;

            string path = Path.Combine(ImagesDirectory, fileName);
            if (!File.Exists(path)) return Placeholder;

            try
            {
                var b = new BitmapImage();
                b.BeginInit();
                b.CacheOption = BitmapCacheOption.OnLoad;
                b.DecodePixelWidth = 300;
                b.UriSource = new Uri(path);
                b.EndInit();
                b.Freeze();
                return b;
            }
            catch
            {
                return Placeholder;
            }
        }
        /// <summary>
        /// Загружает изображение с диска для предпросмотра
        /// </summary>
        /// <param name="path">путь к файлу</param>
        /// <returns>изображение</returns>
        public static BitmapImage LoadFile(string path)
        {
            var b = new BitmapImage();
            b.BeginInit();
            b.CacheOption = BitmapCacheOption.OnLoad;
            b.UriSource = new Uri(path);
            b.EndInit();
            b.Freeze();
            return b;
        }

        /// <summary>
        /// импорт фотографии с генерацией неповторяющегося имени
        /// </summary>
        /// <returns>возвращает новое имя файла</returns>
        public static string Import(string sourcePath)
        {
            if (!Directory.Exists(ImagesDirectory))
                Directory.CreateDirectory(ImagesDirectory);
            string ext = Path.GetExtension(sourcePath);
            string newFileName = Guid.NewGuid().ToString() + ext;
            string dest = Path.Combine(ImagesDirectory, newFileName);

            File.Copy(sourcePath, dest);
            return newFileName;
        }

        /// <summary>
        /// проверка размеров файла
        /// </summary>
        /// <param name="path">путь</param>
        /// <returns>фото, если соблюдает правила размера</returns>
        public static bool FitsLimit(string path)
        {
            try
            {
                var decoder = BitmapDecoder.Create(new Uri(path), BitmapCreateOptions.DelayCreation, BitmapCacheOption.None);
                var frame = decoder.Frames[0];
                return frame.PixelWidth <= 300 && frame.PixelHeight <= 200;
            }
            catch { return false; }
        }

        /// <summary>
        /// удаление файла
        /// </summary>
        /// <param name="fileName">имя файла</param>
        public static void Delete(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return;

            try
            {
                string path = Path.Combine(ImagesDirectory, fileName);
                if (File.Exists(path)) File.Delete(path);
            }
            catch { }
        }
    }
}
