using System.Windows.Forms;

namespace FF7PSXtoPC
{
    public class Program
    {
        private static PSXData ReadPSXModel(Stream stream)
        {
            var ret = new PSXData();

            using (var reader = new BinaryReader(stream))
            {
                ret.NumberOfSections = reader.ReadUInt32();

                // First two pointers are always pointing to bone and model setting data
                ret.BoneDataPointer = reader.ReadUInt32();
                ret.ModelSettingsPointer = reader.ReadUInt32();

                // Prepare the animation data array
                ret.AnimationDataPointer = new uint[ret.NumberOfSections];

                // Load number of sections
                var numAnimations = 0;
                for (int i = 0; i < ret.AnimationDataPointer.Length; i++)
                {
                    ret.AnimationDataPointer[i] = reader.ReadUInt32();

                    var currentPosition = reader.BaseStream.Position;
                    reader.BaseStream.Seek(ret.AnimationDataPointer[i], SeekOrigin.Begin);
                    var header = reader.ReadUInt32();
                    reader.BaseStream.Seek(currentPosition, SeekOrigin.Begin);

                    if (header == 0x00000010)
                    {
                        // TIM header section found, break the cycle
                        ret.TextureSectionPointer = ret.AnimationDataPointer[i];
                        break;
                    }
                    else
                        numAnimations++;
                }

                // Resize the animation sections ( remove the last one as it's the Texture Section )
                Array.Resize(ref ret.AnimationDataPointer, numAnimations);

                // Load weapon section pointers
                ret.WeaponDataPointer = new uint[ret.NumberOfSections - ret.AnimationDataPointer.Length - 3];
                for (int i = 0; i < ret.WeaponDataPointer.Length; i++)
                {
                    ret.WeaponDataPointer[i] = reader.ReadUInt32();
                }

                // Load bone data
                ret.ModelData.BoneData = new BoneData(reader);

                // Skip the model setting data ( kind of undocumented, not needed )
                _ = reader.ReadBytes((int)(ret.AnimationDataPointer[0] - ret.ModelSettingsPointer));
                
                // Load animation data
                ret.ModelData.AnimationData = new AnimationData(reader, ret.AnimationDataPointer);

                // Load texture data
                ret.ModelData.TIMData = new TIMData(reader);

                // Load weapon data
                ret.ModelData.WeaponData = new BoneData(reader);
            }

            return ret;
        }

        [STAThread]
        public static void Main()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Select a File",
                Filter = "PSX Battle Model (*.LZS)|*.LZS",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                var psxData = ReadPSXModel(
                    new MemoryStream(
                        LZS.DecompressAllWithHeader(
                            File.ReadAllBytes(openFileDialog.FileName)
                        )
                    )
                );

                // Generate PC Battle files
            }
        }
    }
}