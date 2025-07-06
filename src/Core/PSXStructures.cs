namespace FF7PSXtoPC
{
    struct PSXModel
    {
        public BoneData BoneData;
        public AnimationData AnimationData;
        public TIMData TIMData;
        public BoneData WeaponData;
    }

    struct PSXData
    {
        public uint NumberOfSections;
        public uint BoneDataPointer;
        public uint ModelSettingsPointer;
        public uint[] AnimationDataPointer;
        public uint TextureSectionPointer;
        public uint[] WeaponDataPointer;
        public PSXModel ModelData;
    }
}
