using System;
using System.Collections.Generic;
using System.Text;
using NDesk.Options;

namespace NBTUtil
{
    public enum ConsoleCommand
    {
        None,
        Print,
        PrintTree,
        SetValue,
        SetList,
        Json,
        Help,
    }

    class ConsoleOptions
    {
        private OptionSet _options;
        private string _currentKey;

        //public string FilePath { get; private set; }
        //public string TagPath { get; private set; }
        public string Path { get; private set; }

        public ConsoleCommand Command { get; private set; }
        public List<string> Values { get; private set; }
        public bool ShowTypes { get; private set; }

        public ConsoleOptions ()
        {
            Command = ConsoleCommand.None;
            Values = new List<string>();

            _options = new OptionSet() {
                { "path=", Properties.Resources.HelpOptionPathDesc, v => Path = v },
                { "print", Properties.Resources.HelpOptionPrintDesc, v => Command = ConsoleCommand.Print },
                { "printtree", Properties.Resources.HelpOptionPrintTreeDesc, v => Command = ConsoleCommand.PrintTree },
                { "types", Properties.Resources.HelpOptionTypesDesc, v => ShowTypes = true },
                { "json=", Properties.Resources.HelpOptionJsonDesc, v => {
                    Command = ConsoleCommand.Json;
                    Values.Add(v);
                }},
                { "setvalue=", Properties.Resources.HelpOptionSetValueDesc, v => { 
                    Command = ConsoleCommand.SetValue;
                    _currentKey = "setvalue";
                    if (!string.IsNullOrEmpty(v))
                        Values.Add(v);
                }},
                { "setlist=", Properties.Resources.HelpOptionSetListDesc, v => {
                    Command = ConsoleCommand.SetList;
                    _currentKey = "setlist";
                    if (!string.IsNullOrEmpty(v))
                        Values.Add(v);
                }},
                { "help", Properties.Resources.HelpOptionHelpDesc, v => Command = ConsoleCommand.Help },
                { "<>", v => {
                    switch (_currentKey) {
                        case "setvalue":
                        case "setlist":
                            Values.Add(v);
                            break;
                    }
                }},
            };
        }

        public void Parse (string[] args)
        {
            _options.Parse(args);
        }

        public void PrintUsage ()
        {
            Console.WriteLine(Properties.Resources.HelpTitle);
            _options.WriteOptionDescriptions(Console.Out);
        }
    }
}
