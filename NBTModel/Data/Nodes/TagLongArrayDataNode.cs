using System;
using Substrate.Nbt;

namespace NBTExplorer.Model
{
    public class TagLongArrayDataNode : TagDataNode
    {
        public TagLongArrayDataNode(TagNodeLongArray tag)
            : base(tag)
        { }

        protected new TagNodeLongArray Tag
        {
            get { return base.Tag as TagNodeLongArray; }
        }

        public override bool CanEditNode
        {
#if WINDOWS
            get { return true; }
#else
            get { return false; }
#endif
        }

        public override bool EditNode()
        {
            return EditLongHexValue(Tag);
        }

        public override string NodeDisplay
        {
            get { return NodeDisplayPrefix + Tag.Data.Length + " " + ((Tag.Data.Length == 0) ? Properties.Resources.SuffixLongIntegerZero :
                                                                      (Tag.Data.Length == 1) ? Properties.Resources.SuffixLongIntegerOne :
                                                                      (Tag.Data.Length == 2) ? Properties.Resources.SuffixLongIntegerTwo :
                                                                      (Tag.Data.Length >= 3 && Tag.Data.Length <= 9) ? Properties.Resources.SuffixLongIntegerFew :
                                                                      (Tag.Data.Length >= 10) ? Properties.Resources.SuffixLongIntegerMany :
                                                                            Properties.Resources.SuffixLongIntegerOther); }
        }
    }
}
