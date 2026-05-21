using Microsoft.VisualBasic;
using NAudio.Wave;

namespace MyFirstApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //string audioFile = "./media/test1.wav";
            //writeToDrive(slowed(audioFile), "output.wav");
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
        static void Play(string filePath)
        {
            var audioFileReader = new AudioFileReader(filePath);

            using (var outputDevice = new WaveOutEvent())
            {
                outputDevice.Init(audioFileReader);
                outputDevice.Play();
                TimeSpan duration = audioFileReader.TotalTime;
                int sampleRate = audioFileReader.WaveFormat.SampleRate;
                int channels = audioFileReader.WaveFormat.Channels;
                int bits = audioFileReader.WaveFormat.BitsPerSample;

                // Display the information
                Console.WriteLine($"Duration: {duration}");
                Console.WriteLine($"Sample Rate: {sampleRate}");
                Console.WriteLine($"Channels: {channels}");
                Console.WriteLine($"Bits: {bits}");

                while (outputDevice.PlaybackState == PlaybackState.Playing)
                {
                    System.Threading.Thread.Sleep(1000);
                }
            }
        }
        static void writeToDrive(float[] bytes, string fileName)
        {
            int samplesRate = 44100;
            int channels = 2;
            int bits = 32;

            using (var waveFileWriter = new WaveFileWriter(fileName, WaveFormat.CreateIeeeFloatWaveFormat(samplesRate, channels)))
            {
                waveFileWriter.WriteSamples(bytes, 0, bytes.Length);
                waveFileWriter.Flush();
            }
        }

        static float[] reverse(string filePath)
        {
            var audioFileReader = new AudioFileReader(filePath);
            float[] buffer = new float[audioFileReader.Length / 4];
            int samplesRead = audioFileReader.Read(buffer, 0, buffer.Length);

            float[] reversebuffer = new float[samplesRead];


            for (int i = 0; i < samplesRead; i++)
            {
                //reversebuffer[i] = buffer[samplesRead - 1 - i];
                reversebuffer[i] = -1 * buffer[i];
            }
            return reversebuffer;
        }

        static float[] merge(string filePath1, string filePath2)
        {
            var audioFileReader1 = new AudioFileReader(filePath1);
            var audioFileReader2 = new AudioFileReader(filePath2);
            float[] firstBuffer = new float[audioFileReader1.Length / 4];
            float[] secondBuffer = new float[audioFileReader2.Length / 4];
            float[] finalBuffer = new float[audioFileReader1.Length > audioFileReader2.Length ? audioFileReader2.Length / 4 : audioFileReader1.Length / 4];

            // Scale each sample in the buffer
            int samplesRead1 = audioFileReader1.Read(firstBuffer, 0, firstBuffer.Length);
            int samplesRead2 = audioFileReader2.Read(secondBuffer, 0, secondBuffer.Length);

            for (int i = 0; i < (samplesRead1 > samplesRead2 ? samplesRead2 : samplesRead1); i++)
            {
                finalBuffer[i] = 0.2f * firstBuffer[i] + 0.8f * secondBuffer[i];
            }
            return finalBuffer;
        }

        static float[] toMono(string filePath)
        {
            var audioFileReader = new AudioFileReader(filePath);
            float[] buffer = new float[audioFileReader.Length / 4];
            int samplesRead = audioFileReader.Read(buffer, 0, buffer.Length);

            float[] monobuffer = new float[samplesRead / 2];


            for (int i = 0; i < samplesRead - 1; i += 2)
            {
                monobuffer[i / 2] = (buffer[i] + buffer[i + 1]) / 2;
            }
            return monobuffer;
        }

        static float[] slowed(string filePath)
        {
            var audioFileReader = new AudioFileReader(filePath);
            int totalSamples = (int) audioFileReader.Length / 4;

            float[] originalBuffer = new float[totalSamples];

            int sampleRead = audioFileReader.Read(originalBuffer,0, originalBuffer.Length);

            int newSampleCount = sampleRead * 2;
            float[] slowBuffer = new float[newSampleCount];
            

            for (int i = 0; i < sampleRead; i++)
            {
                slowBuffer[i * 2] = originalBuffer[i];
                slowBuffer[i * 2 + 1] = originalBuffer[i];
            }
            return slowBuffer;
        }
    }

}