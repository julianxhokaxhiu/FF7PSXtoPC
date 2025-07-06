using System.Runtime.InteropServices;

namespace FF7PSXtoPC
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct AnimFrameMiniHeader
    {
        public short NumFrames;
        public short BlockSize;
    }

    struct AnimationFrameData
    {
        public AnimFrameMiniHeader AnimFrameMiniHeader;
        public byte[] FrameData;
        public byte[/* (4 - (AnimFrameMiniHeader.BlockSize + 5) % 4)) % 4 */] Padding;
    }

    struct AnimationData
    {
        public AnimationFrameData[] Frames;

        public AnimationData(BinaryReader reader, uint[] animPointers)
        {
            // TODO: Find the real length
            Frames = new AnimationFrameData[animPointers.Length];

            for (int i = 0; i < Frames.Length; i++)
            {
                Frames[i].AnimFrameMiniHeader = reader.ReadStruct<AnimFrameMiniHeader>();
                Frames[i].FrameData = reader.ReadBytes(Frames[i].AnimFrameMiniHeader.BlockSize);
                var padding = (int)(i+1 < Frames.Length ? animPointers[i + 1] - reader.BaseStream.Position : 0);
                if (padding > 0) Frames[i].Padding = reader.ReadBytes(padding);
            }
        }
    }
}
