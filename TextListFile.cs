// Reads a text file into a list. Groundbreaking. Revolutionary. Necessary.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.IO;
using static Straymode.MainCode;

namespace Straymode
{
    // Behold, a class.
    public class TextListFile
    {
        public string FilePath { get; }
        public string DefaultText { get; }

        public string emptyidtext { get; }

        public List<string> TextList { get; private set; }

        // Look, it works. Don't ask.
        public TextListFile(string path, string defaultText, string emptyidtext = "#")
        {
            FilePath = path;
            DefaultText = defaultText;
            this.emptyidtext = emptyidtext;
        }

        // Load the file. Pray it exists.
        public void Load()
        {
            if (!File.Exists(FilePath))
            {
                MainCode.DisplayMenuPopup = true;
                Clear();
                return;
            }

            try
            {
                TextList = ReadFromFile(FilePath);
                if (TextList == null)
                {
                    TextList = new List<string>(0);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Error loading text file at path {FilePath}");
                Debug.LogException(ex);
                TextList = new List<string>(0);
                return;
            }
            CheckEmpty();
        }

        // Empty? Like my wallet after a Steam sale.
        public bool CheckEmpty()
        {
            bool empty = File.ReadAllText(FilePath) == DefaultText || File.ReadAllText(FilePath) == null || File.ReadAllText(FilePath) == "" || File.ReadAllText(FilePath).Contains(emptyidtext);
            //Log("[Straymode] Text List is "+(empty?"Empty":"Not empty"),2);
            return empty;
        }

        // Marie Kondo'd.
        public void Clear()
        {
            File.WriteAllText(FilePath, emptyidtext + "\n" + DefaultText);
            TextList = new List<string>(0);
            CheckEmpty();
        }

        // Lines, but listier.
        private List<string> LinesToList(string text)
        {
            return new List<string>(text.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.TrimEnd('\n', '\r')));
        }

        // Reading is fundamental.
        private List<string> ReadFromFile(string path)
        {
            //Log("[Straymode] " + LinesToList(File.ReadAllText(path)), 3);
            if (CheckEmpty() == false)
                return LinesToList(File.ReadAllText(path));
            else
                return new List<string>(0);
        }
    }
}
