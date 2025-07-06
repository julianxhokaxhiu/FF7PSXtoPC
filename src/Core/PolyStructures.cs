using System;
using System.Runtime.InteropServices;

namespace FF7PSXtoPC
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct PolyCount
    {
        public ushort Size;
        public ushort TexPage;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct Vertex
    {
        public short X;
        public short Y;
        public short Z;
        public short W;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct Color
    {
        public byte Red;
        public byte Green;
        public byte Blue;
        public byte Unused;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct PolyIndices
    {
        public ushort A;
        public ushort B;
        public ushort C;
        public ushort D;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct ColorTriangle
    {
        public PolyIndices Vertexs;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        public Color[] Colors;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct ColorQuadric
    {
        public PolyIndices Vertexs;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public Color[] Colors;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct TexTriangle
    {
        PolyIndices Vertex;
        public byte U0, V0;
        public ushort Flags;
        public byte U1, V1;
        public byte U2, V2;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct TexQuadric
    {
        PolyIndices Vertex;
        public byte U0, V0;
        public ushort Flags;
        public byte U1, V1;
        public byte U2, V2;
        public byte U3, V3;
        public ushort Unused;
    }

    struct PolyData
    {
        public PolyCount VertexHeader;
        public Vertex[] VertexData;
        public short NumberOfTexPolygons;
        public short TexPolygonFlags;
        public TexTriangle[] TexPolygons;
        public short NumberofTexQuadrics;
        public short TexQuadricsFlags;
        public TexQuadric[] TexQuadrics;
        public short NumberOfColorPolygons;
        public short ColorPolygonFlags;
        public ColorTriangle[] ColorPolygons;
        public short NumberOfColorQuadrics;
        public short ColorQuadricFlags;
        public ColorQuadric[] ColorQuadrics;

        public PolyData(BinaryReader reader)
        {
            // Vertex Data
            VertexHeader = reader.ReadStruct<PolyCount>();
            var numVertices = VertexHeader.Size / Marshal.SizeOf<Vertex>();
            VertexData = new Vertex[numVertices];
            for (int i = 0; i < numVertices; i++)
                VertexData[i] = reader.ReadStruct<Vertex>();
            
            // Tex Polygons
            NumberOfTexPolygons = reader.ReadInt16();
            TexPolygonFlags = reader.ReadInt16();

            if (NumberOfTexPolygons > 0)
            {
                TexPolygons = new TexTriangle[NumberOfTexPolygons];

                for (int i = 0; i < NumberOfTexPolygons; i++)
                    TexPolygons[i] = reader.ReadStruct<TexTriangle>();
            }

            // Tex Quadrics
            NumberofTexQuadrics = reader.ReadInt16();
            TexQuadricsFlags = reader.ReadInt16();

            if (NumberofTexQuadrics > 0)
            {
                TexQuadrics = new TexQuadric[NumberofTexQuadrics];

                for (int i = 0; i < NumberofTexQuadrics; i++)
                    TexQuadrics[i] = reader.ReadStruct<TexQuadric>();
            }

            // Color Polygons
            NumberOfColorPolygons = reader.ReadInt16();
            ColorPolygonFlags = reader.ReadInt16();

            if (NumberOfColorPolygons > 0)
            {
                ColorPolygons = new ColorTriangle[NumberOfColorPolygons];

                for (int i = 0; i < NumberOfColorPolygons; i++)
                    ColorPolygons[i] = reader.ReadStruct<ColorTriangle>();
            }

            // Color Quadrics
            NumberOfColorQuadrics = reader.ReadInt16();
            ColorQuadricFlags = reader.ReadInt16();

            if (NumberOfColorQuadrics > 0)
            {
                ColorQuadrics = new ColorQuadric[NumberOfColorQuadrics];

                for (int i = 0; i < NumberOfColorQuadrics; i++)
                    ColorQuadrics[i] = reader.ReadStruct<ColorQuadric>();
            }     
        }
    }
}
