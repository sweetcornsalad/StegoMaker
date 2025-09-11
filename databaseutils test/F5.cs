using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net.Http.Headers;
using System.Threading;
using huffman_test;

namespace databaseutils_test
{
    internal class F5 : ISteg
    {
        public bool Encode(string secretPath, string obfuscatorPath)
        {
            BMPImage obfusAsBMP = ExtractImage(obfuscatorPath);
            /*
            ImageSection[] YArray = GetBrightnessArray(obfusAsBMP);

            CentreZero(YArray);
            DCTII(YArray);

            JPEGImage stego = new JPEGImage();
            stego.InitialiseArray(YArray);

            Quantise(stego);
            MatrixEncode(stego, obfuscatorPath);

            */

            return true;
        }
        
        public string Decode(string stegoPath)
        {
            return "reg";
        }

        private static double ReadDimensions(byte[] bmpAsBytes, int index)
        {
            double value = 0;
            int count = 0;

            for (int i = index; i <= index + 3; i++)
            {
                value += Math.Pow(256, count) * bmpAsBytes[i];
                count++;
            }

            return value;
        }

        private BMPImage ExtractImage(string imagePath)
        {
            bool failed = false;

            byte[] bmpAsBytes = File.ReadAllBytes(imagePath);

            if (!(bmpAsBytes[0] == 66 && bmpAsBytes[1] == 77))
            {
                failed = true;
                Console.WriteLine("it failed");
            }

            double width = ReadDimensions(bmpAsBytes, 18);
            double length = ReadDimensions(bmpAsBytes, 22);

            Console.WriteLine(width);
            Console.WriteLine(length);

            ImageSection[,] imageSections = new ImageSection[(int)length / 8, (int)width / 8];

            double startIndex = ReadDimensions(bmpAsBytes, 10);

            Console.WriteLine(bmpAsBytes[(int)startIndex + 1]);

            
            return new BMPImage();
        }
        /*
        private ImageSection[] GetBrightnessArray(BMPImage bmpImage)
        {

        }

        private void CentreZero(ImageSection[] YArray)
        {

        }

        private void DCTII(ImageSection[] YArray)
        {

        }

        private void Quantise(JPEGImage stego)
        {

        }

        private string CreatePassword()
        {

        }

        private void MatrixEncode(JPEGImage stego, string secretPath)
        {

        }
        */
    }
}


