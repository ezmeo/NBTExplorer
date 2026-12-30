using Substrate.Nbt;
using System;
using System.IO;

namespace NBTModel.Interop
{
    public class NbtClipboardData
    {
        public string Name { get; set; }

        public TagNode Node { get; set; }

        public NbtClipboardData (string name, TagNode node)
        {
            Name = name;
            Node = node;
        }

        public static byte[] SerializeNode (TagNode node)
        {
            TagNodeCompound root = new TagNodeCompound
            {
                { "root", node }
            };
            NbtTree tree = new NbtTree(root);

            using (MemoryStream ms = new MemoryStream()) {
                tree.WriteTo(ms);
                byte[] data = new byte[ms.Length];
                Array.Copy(ms.GetBuffer(), data, ms.Length);

                return data;
            }
        }

        public static TagNode DeserializeNode (byte[] data)
        {
            NbtTree tree = new NbtTree();
            using (MemoryStream ms = new MemoryStream(data)) {
                tree.ReadFrom(ms);
            }

            TagNodeCompound root = tree.Root;
            if (root == null || !root.ContainsKey("root"))
                return null;

            return root["root"];
        }
    }
}
