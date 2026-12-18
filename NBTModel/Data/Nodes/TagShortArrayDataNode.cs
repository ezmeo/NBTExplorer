using System;
using Substrate.Nbt;

namespace NBTExplorer.Model
{
    public class TagShortArrayDataNode : TagDataNode
    {
        public TagShortArrayDataNode (TagNodeShortArray tag)
            : base(tag)
        { }

        protected new TagNodeShortArray Tag
        {
            get { return base.Tag as TagNodeShortArray; }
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
            return EditShortHexValue(Tag);
        }

        public override string NodeDisplay
        {
            get { return NodeDisplayPrefix + Tag.Data.Length + " " + ((Tag.Data.Length == 0) ? Properties.Resources.SuffixShortIntegerZero :
                                                                      (Tag.Data.Length == 1) ? Properties.Resources.SuffixShortIntegerOne :
                                                                      (Tag.Data.Length == 2) ? Properties.Resources.SuffixShortIntegerTwo :
                                                                      (Tag.Data.Length >= 3 && Tag.Data.Length <= 9) ? Properties.Resources.SuffixShortIntegerFew :
                                                                      (Tag.Data.Length >= 10) ? Properties.Resources.SuffixShortIntegerMany :
                                                                            Properties.Resources.SuffixShortIntegerOther); }
        }
    }
}
