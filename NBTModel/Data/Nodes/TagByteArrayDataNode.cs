using System;
using Substrate.Nbt;

namespace NBTExplorer.Model
{
    public class TagByteArrayDataNode : TagDataNode
    {
        public TagByteArrayDataNode (TagNodeByteArray tag)
            : base(tag)
        { }

        protected new TagNodeByteArray Tag
        {
            get { return base.Tag as TagNodeByteArray; }
        }

        public override bool CanEditNode
        {
#if WINDOWS
            get { return true; }
#else
            get { return false; }
#endif
        }

        public override bool EditNode ()
        {
            return EditByteHexValue(Tag);
        }

        public override string NodeDisplay
        {
            get { return NodeDisplayPrefix + Tag.Data.Length + " " + ( (Tag.Data.Length == 0) ? Properties.Resources.SuffixByteZero :
                                                                       (Tag.Data.Length == 1) ? Properties.Resources.SuffixByteOne :
                                                                       (Tag.Data.Length == 2) ? Properties.Resources.SuffixByteTwo :
                                                                       (Tag.Data.Length >=3 && Tag.Data.Length <=9) ? Properties.Resources.SuffixByteFew :
                                                                       (Tag.Data.Length >= 10) ? Properties.Resources.SuffixByteMany:
                                                                            Properties.Resources.SuffixByteOther); }
        }
    }
}
