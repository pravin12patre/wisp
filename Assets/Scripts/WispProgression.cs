using UnityEngine;

namespace WispGame
{
    /// <summary>Persistent star economy and cosmetic ownership for characters, trails and worlds.</summary>
    public static class WispProgression
    {
        const string CharacterKey="WISP_SELECTED_CHARACTER";
        const string TrailKey="WISP_SELECTED_TRAIL";
        const string WorldKey="WISP_SELECTED_WORLD";
        public static int SelectedCharacter { get => PlayerPrefs.GetInt(CharacterKey,0); }
        public static int SelectedTrail { get => PlayerPrefs.GetInt(TrailKey,0); }
        public static int SelectedWorld { get => PlayerPrefs.GetInt(WorldKey,0); }

        public static readonly string[] CharacterNames={"Wisp","Mint","Pip"};
        public static readonly int[] CharacterCosts={0,30,75};
        public static readonly string[] TrailNames={"Cloud Puff","Star Dust","Rainbow"};
        public static readonly int[] TrailCosts={0,20,50};
        public static readonly string[] WorldNames={"Sunny Meadow","Moon Garden","Candy Clouds"};
        public static readonly int[] WorldCosts={0,40,100};

        public static bool Owned(string category,int index)
        {
            int cost=Cost(category,index);
            return PlayerPrefs.GetInt(Key(category,index),index==0?1:0)==1 || (cost==0);
        }
        public static int Cost(string category,int index)
        {
            int[] costs=category=="CHARACTERS"?CharacterCosts:category=="TRAILS"?TrailCosts:WorldCosts;
            return index>=0&&index<costs.Length?costs[index]:int.MaxValue;
        }
        public static string ItemName(string category,int index)
        {
            string[] names=category=="CHARACTERS"?CharacterNames:category=="TRAILS"?TrailNames:WorldNames;
            return index>=0&&index<names.Length?names[index]:"Unknown";
        }
        static string Key(string category,int index)=>"WISP_OWNED_"+category+"_"+index;
        public static bool Unlock(string category,int index,int stars)
        {
            if(index<0||index>=3) return false;
            if(Owned(category,index)) return true;
            int cost=Cost(category,index);
            if(stars<cost) return false;
            PlayerPrefs.SetInt(Key(category,index),1);
            PlayerPrefs.Save();
            return true;
        }
        public static bool Select(string category,int index)
        {
            if(index<0||index>=3||!Owned(category,index)) return false;
            string key=category=="CHARACTERS"?CharacterKey:category=="TRAILS"?TrailKey:WorldKey;
            PlayerPrefs.SetInt(key,index);
            PlayerPrefs.Save();
            return true;
        }
    }
}