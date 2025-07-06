using System.Runtime.InteropServices;

namespace FF7PSXtoPC
{
    struct Bone
    {
        public ushort Parent;
        public short Length;
        public uint Offset;
        public PolyData Data;
    }

    struct BoneData
    {
        public uint NumberOfBones;
        public uint RootBone1;
        public uint RootBone2;
        public Bone[] Bones;

        public BoneData(BinaryReader reader)
        {
            NumberOfBones = reader.ReadUInt32();
            RootBone1 = reader.ReadUInt32();
            RootBone2 = reader.ReadUInt32();

            Bones = new Bone[NumberOfBones];

            // Read Bone Header
            for (int i = 0; i < NumberOfBones; i++)
            {
                Bones[i].Parent = reader.ReadUInt16();
                Bones[i].Length = reader.ReadInt16();
                Bones[i].Offset = reader.ReadUInt32();
            }

            // Read Bone Data
            for (int i = 0; i < NumberOfBones; i++)
            {
                if (Bones[i].Offset > 0) Bones[i].Data = new PolyData(reader);
            }
        }
    }
}
