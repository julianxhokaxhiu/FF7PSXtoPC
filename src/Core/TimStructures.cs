using System.Runtime.InteropServices;

namespace FF7PSXtoPC
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct TimHeader
    {
        public byte Tag; // Always 0x10
        public byte Version; // Always 0x0
        public ushort Padding;
        public uint Bpp; // 00 = 4-bit, 01 = 8-bit, 10 = 16-bit, 11 = 24-bit, 20 = CLP flag
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct ImageHeader
    {
        public uint Length;
        public short X;
        public short Y;
        public short Width;
        public short Height;
    }

    struct ImageData
    {
        public ImageHeader Header;
        public ushort[/* ImageHeader.Width * ImageHeader.Height */] Data;
    }

    struct TIMData
    {
        public TimHeader Header;
        public ImageData CLUT;
        public ImageData Image;

        public TIMData(BinaryReader reader)
        {
            int size = 0;
            byte[] buffer;

            Header = reader.ReadStruct<TimHeader>();

            // CLUT
            CLUT.Header = reader.ReadStruct<ImageHeader>();
            size = CLUT.Header.Width * CLUT.Header.Height;
            CLUT.Data = new ushort[size];
            buffer = reader.ReadBytes(size * sizeof(ushort));
            Buffer.BlockCopy(buffer, 0, CLUT.Data, 0, buffer.Length);

            // Image Data
            Image.Header = reader.ReadStruct<ImageHeader>();
            size = size = Image.Header.Width * Image.Header.Height;
            Image.Data = new ushort[size];
            buffer = reader.ReadBytes(size * sizeof(ushort));
            Buffer.BlockCopy(buffer, 0, Image.Data, 0, buffer.Length);
        }
    }
}
