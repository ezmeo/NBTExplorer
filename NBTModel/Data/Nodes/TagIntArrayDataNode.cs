using System;
using Substrate.Nbt;

namespace NBTExplorer.Model
{
    public class TagIntArrayDataNode : TagDataNode
    {
        public TagIntArrayDataNode (TagNodeIntArray tag)
            : base(tag)
        { }

        protected new TagNodeIntArray Tag
        {
            get { return base.Tag as TagNodeIntArray; }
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
            return EditIntHexValue(Tag);
        }

        public override string NodeDisplay
        {
            get { return NodeDisplayPrefix + Tag.Data.Length + " " + ((Tag.Data.Length == 0) ? Properties.Resources.SuffixIntegerZero :
                                                                      (Tag.Data.Length == 1) ? Properties.Resources.SuffixIntegerOne :
                                                                      (Tag.Data.Length == 2) ? Properties.Resources.SuffixIntegerTwo :
                                                                      (Tag.Data.Length >= 3 && Tag.Data.Length <= 9) ? Properties.Resources.SuffixIntegerFew :
                                                                      (Tag.Data.Length >= 10) ? Properties.Resources.SuffixIntegerMany :
                                                                            Properties.Resources.SuffixIntegerOther); }
        }
    }
}
