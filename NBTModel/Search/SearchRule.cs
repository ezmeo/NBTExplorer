using Substrate.Nbt;
using System.Collections.Generic;

namespace NBTExplorer.Model.Search
{
    public enum NumericOperator
    {
        Equals,
        NotEquals,
        GreaterThan,
        LessThan,
        Any,
    }

    public enum StringOperator
    {
        Equals,
        NotEquals,
        Contains,
        NotContains,
        StartsWith,
        EndsWith,
        Any,
    }

    public enum WildcardOperator
    {
        Equals,
        NotEquals,
        Any,
    }

    public abstract class SearchRule
    {
        public static readonly Dictionary<NumericOperator, string[]> NumericOpStrings = new Dictionary<NumericOperator, string[]>() {
            { NumericOperator.Equals, new string[]{Properties.Resources.NumericOperatorEqual, Properties.Resources.NumericOperatorEqualDisp } },
            { NumericOperator.NotEquals, new string[]{Properties.Resources.NumericOperatorNotEqual, Properties.Resources.NumericOperatorNotEqualDisp } },
            { NumericOperator.GreaterThan, new string[]{Properties.Resources.NumericOperatorGreaterThan, Properties.Resources.NumericOperatorGreaterThanDisp } },
            { NumericOperator.LessThan, new string[]{Properties.Resources.NumericOperatorLessThan, Properties.Resources.NumericOperatorLessThanDisp } },
            { NumericOperator.Any, new string[]{Properties.Resources.NumericOperatorAny, Properties.Resources.NumericOperatorAnyDisp } },
        };

        public static readonly Dictionary<StringOperator, string[]> StringOpStrings = new Dictionary<StringOperator, string[]>() {
            { StringOperator.Equals, new string[]{Properties.Resources.StringOperatorEqual, Properties.Resources.StringOperatorEqualDisp } },
            { StringOperator.NotEquals, new string[]{Properties.Resources.StringOperatorNotEqual, Properties.Resources.StringOperatorNotEqualDisp } },
            { StringOperator.Contains, new string[]{Properties.Resources.StringOperatorContain, Properties.Resources.StringOperatorContainDisp } },
            { StringOperator.NotContains, new string[]{Properties.Resources.StringOperatorNotContain, Properties.Resources.StringOperatorNotContainDisp } },
            { StringOperator.StartsWith, new string[]{Properties.Resources.StringOperatorStartWith, Properties.Resources.StringOperatorStartWithDisp } },
            { StringOperator.EndsWith, new string[]{Properties.Resources.StringOperatorEndWith, Properties.Resources.StringOperatorEndWithDisp } },
            { StringOperator.Any, new string[]{Properties.Resources.StringOperatorAny, Properties.Resources.StringOperatorAnyDisp } },
        };

        public static readonly Dictionary<WildcardOperator, string[]> WildcardOpStrings = new Dictionary<WildcardOperator, string[]>() {
            { WildcardOperator.Equals, new string[]{ Properties.Resources.WildcardOperatorEqual, Properties.Resources.WildcardOperatorEqualDisp } },
            { WildcardOperator.NotEquals, new string[]{ Properties.Resources.WildcardOperatorNotEqual, Properties.Resources.WildcardOperatorNotEqualDisp } },
            { WildcardOperator.Any, new string[]{ Properties.Resources.WildcardOperatorAny, Properties.Resources.WildcardOperatorAnyDisp } },
        };

        public abstract string NodeDisplay { get; }

        public virtual bool Matches (TagCompoundDataNode container, List<TagDataNode> matchedNodes)
        {
            return false;
        }

        public virtual bool CanAddRules
        {
            get { return false; }
        }

        protected static TagDataNode GetChild (TagCompoundDataNode container, string name)
        {
            foreach (var child in container.Nodes) {
                if (child is TagDataNode tagChild && tagChild.NodeName == name)
                    return tagChild;
            }

            return null;
        }
    }

    public abstract class GroupRule : SearchRule
    {
        protected GroupRule ()
        {
            Rules = new List<SearchRule>();
        }

        public List<SearchRule> Rules { get; set; }

        public override bool CanAddRules
        {
            get { return true; }
        }
    }

    public class UnionRule : GroupRule
    {
        public override string NodeDisplay
        {
            get { return Properties.Resources.UnionRuleMatchAny; }
        }

        public override bool Matches (TagCompoundDataNode container, List<TagDataNode> matchedNodes)
        {
            foreach (var rule in Rules) {
                if (rule.Matches(container, matchedNodes))
                    return true;
            }

            return false;
        }
    }

    public class IntersectRule : GroupRule
    {
        public override string NodeDisplay
        {
            get { return Properties.Resources.IntersectRuleMatchAll; }
        }

        public override bool Matches (TagCompoundDataNode container, List<TagDataNode> matchedNodes)
        {
            foreach (var rule in Rules) {
                if (!rule.Matches(container, matchedNodes))
                    return false;
            }

            return true;
        }
    }

    public class RootRule : IntersectRule
    {
        public override string NodeDisplay
        {
            get { return Properties.Resources.RootRuleSearch; }
        }
    }

    public abstract class TagRule : SearchRule
    {
        public TagType TagType { get; set; }
        public string Name { get; set; }

        protected T LookupTag<T> (TagCompoundDataNode container, string name)
            where T : TagNode
        {
            return container.NamedTagContainer.GetTagNode(name) as T;
        }
    }

    public abstract class IntegralTagRule<T> : TagRule
        where T : TagNode
    {
        public long Value { get; set; }

        public NumericOperator Operator { get; set; }

        public override string NodeDisplay
        {
            get { return string.Format("{0}: {1} {2}", Name, NumericOpStrings[Operator][0], Operator != NumericOperator.Any ? Value.ToString() : ""); }
        }

        public override bool Matches (TagCompoundDataNode container, List<TagDataNode> matchedNodes)
        {
            TagDataNode childNode = GetChild(container, Name);
            T data = LookupTag<T>(container, Name);
            if (data == null)
                return false;

            switch (Operator) {
                case NumericOperator.Equals:
                    if (data.ToTagLong() != Value)
                        return false;
                    break;
                case NumericOperator.NotEquals:
                    if (data.ToTagLong() == Value)
                        return false;
                    break;
                case NumericOperator.GreaterThan:
                    if (data.ToTagLong() <= Value)
                        return false;
                    break;
                case NumericOperator.LessThan:
                    if (data.ToTagLong() >= Value)
                        return false;
                    break;
                case NumericOperator.Any:
                    break;
                default:
                    return false;
            }

            if (!matchedNodes.Contains(childNode))
                matchedNodes.Add(childNode);

            return true;
        }
    }

    public class ByteTagRule : IntegralTagRule<TagNodeByte>
    { }

    public class ShortTagRule : IntegralTagRule<TagNodeShort>
    { }

    public class IntTagRule : IntegralTagRule<TagNodeInt>
    { }

    public class LongTagRule : IntegralTagRule<TagNodeLong>
    { }

    public abstract class FloatTagRule<T> : TagRule
        where T : TagNode
    {
        public double Value { get; set; }

        public NumericOperator Operator { get; set; }

        public override string NodeDisplay
        {
            get { return string.Format("{0}: {1} {2}", Name, NumericOpStrings[Operator][0], Operator != NumericOperator.Any ? Value.ToString() : ""); }
        }

        public override bool Matches (TagCompoundDataNode container, List<TagDataNode> matchedNodes)
        {
            TagDataNode childNode = GetChild(container, Name);
            T data = LookupTag<T>(container, Name);
            if (data == null)
                return false;

            switch (Operator) {
                case NumericOperator.Equals:
                    if (data.ToTagDouble() != Value)
                        return false;
                    break;
                case NumericOperator.NotEquals:
                    if (data.ToTagDouble() == Value)
                        return false;
                    break;
                case NumericOperator.GreaterThan:
                    if (data.ToTagDouble() <= Value)
                        return false;
                    break;
                case NumericOperator.LessThan:
                    if (data.ToTagDouble() >= Value)
                        return false;
                    break;
                case NumericOperator.Any:
                    break;
                default:
                    return false;
            }
            
            if (!matchedNodes.Contains(childNode))
                matchedNodes.Add(childNode);

            return true;
        }
    }

    public class FloatTagRule : FloatTagRule<TagNodeFloat>
    { }

    public class DoubleTagRule : FloatTagRule<TagNodeDouble>
    { }

    public class StringTagRule : TagRule
    {
        public string Value { get; set; }

        public StringOperator Operator { get; set; }

        public override string NodeDisplay
        {
            get { return string.Format("{0}: {1} {2}", Name, StringOpStrings[Operator][0], Operator != StringOperator.Any ? '"' + Value + '"' : ""); }
        }

        public override bool Matches (TagCompoundDataNode container, List<TagDataNode> matchedNodes)
        {
            TagDataNode childNode = GetChild(container, Name);
            TagNodeString data = LookupTag<TagNodeString>(container, Name);
            if (data == null)
                return false;

            switch (Operator) {
                case StringOperator.Equals:
                    if (data.ToTagString().Data != Value)
                        return false;
                    break;
                case StringOperator.NotEquals:
                    if (data.ToTagString().Data == Value)
                        return false;
                    break;
                case StringOperator.Contains:
                    if (!data.ToTagString().Data.Contains(Value))
                        return false;
                    break;
                case StringOperator.NotContains:
                    if (data.ToTagString().Data.Contains(Value))
                        return false;
                    break;
                case StringOperator.StartsWith:
                    if (!data.ToTagString().Data.StartsWith(Value))
                        return false;
                    break;
                case StringOperator.EndsWith:
                    if (!data.ToTagString().Data.EndsWith(Value))
                        return false;
                    break;
                case StringOperator.Any:
                    break;
                default:
                    return false;
            }

            if (!matchedNodes.Contains(childNode))
                matchedNodes.Add(childNode);

            return true;
        }
    }

    public class WildcardRule : SearchRule
    {
        public string Name { get; set; }
        public string Value { get; set; }

        public WildcardOperator Operator { get; set; }

        public override string NodeDisplay
        {
            get { return string.Format("{0}: {1} {2}", Name, WildcardOpStrings[Operator][0], Operator != WildcardOperator.Any ? Value : ""); }
        }

        public override bool Matches (TagCompoundDataNode container, List<TagDataNode> matchedNodes)
        {
            TagDataNode childNode = GetChild(container, Name);
            TagNode tag = container.NamedTagContainer.GetTagNode(Name);
            if (tag == null)
                return false;

            try {
                switch (tag.GetTagType()) {
                    case TagType.TAG_BYTE:
                    case TagType.TAG_INT:
                    case TagType.TAG_LONG:
                    case TagType.TAG_SHORT:
                        switch (Operator) {
                            case WildcardOperator.Equals:
                                if (long.Parse(Value) != tag.ToTagLong())
                                    return false;
                                break;
                            case WildcardOperator.NotEquals:
                                if (long.Parse(Value) == tag.ToTagLong())
                                    return false;
                                break;
                        }

                        if (!matchedNodes.Contains(childNode))
                            matchedNodes.Add(childNode);
                        return true;
                    case TagType.TAG_FLOAT:
                    case TagType.TAG_DOUBLE:
                        switch (Operator) {
                            case WildcardOperator.Equals:
                                if (double.Parse(Value) != tag.ToTagDouble())
                                    return false;
                                break;
                            case WildcardOperator.NotEquals:
                                if (double.Parse(Value) == tag.ToTagDouble())
                                    return false;
                                break;
                        }
                        
                        if (!matchedNodes.Contains(childNode))
                            matchedNodes.Add(childNode);
                        return true;
                    case TagType.TAG_STRING:
                        switch (Operator) {
                            case WildcardOperator.Equals:
                                if (Value != tag.ToTagString().Data)
                                    return false;
                                break;
                            case WildcardOperator.NotEquals:
                                if (Value == tag.ToTagString().Data)
                                    return false;
                                break;
                        }

                        if (!matchedNodes.Contains(childNode))
                            matchedNodes.Add(childNode);
                        return true;
                }
            }
            catch { }

            return false;
        }

        
    }
}
