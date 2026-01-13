using System.Collections.Generic;
using System.Collections;
using System;
using System.Text.RegularExpressions;

namespace CommonUtility
{
    public class WordChecker
    {
        private HashSet<string> wordList = new HashSet<string>();
        private BitArray firstCharCheck = new BitArray(char.MaxValue);
        private BitArray allCharCheck = new BitArray(char.MaxValue);
        private int maxLength = 0;
        public WordChecker(string[] badWords)
        {
            if (badWords != null)
            {
                foreach (string realword in badWords)
                {
                    if (String.IsNullOrEmpty(realword))
                    {
                        continue;
                    }
                    string word = realword.ToLower();
                    wordList.Add(word);
                    maxLength = Math.Max(maxLength, word.Length);
                    firstCharCheck[word[0]] = true;
                    foreach (char c in word)
                    {
                        allCharCheck[c] = true;
                    }
                }
            }
        }

        public WordChecker()
        {

        }

        public void AddOneBadWord(string badWord)
        {
            if (string.IsNullOrEmpty(badWord))
            {
                return;
            }
            string word = badWord.ToLower();
            wordList.Add(word);
            maxLength = Math.Max(maxLength, word.Length);
            firstCharCheck[word[0]] = true;
            foreach (char c in word)
            {
                allCharCheck[c] = true;
            }
        }
        public void AddBadWords(string[] badWords)
        {
            if (badWords != null)
            {
                foreach (string realword in badWords)
                {
                    AddOneBadWord(realword);
                }
            }
        }

        public bool HasSpecialSymbol(string realtext)
        {
            string text = realtext.ToLower();

            if (text.Contains("  ") || text.Contains("\n") || text.Contains("\r") || text.Contains("\t") || text.Contains("[") || text.Contains("]") || text.Contains("\""))
            {
                return true;
            }
            return false;
        }


        Regex reg = new Regex("^[a-zA-Z0-9_\u4e00-\u9fa5]+$"); //只 汉字，数字，字母
        public bool CheckNameWord(string realtext)
        {
            string text = realtext.ToLower();
            if (reg.IsMatch(text))
            {
                return true;
            }
            return false;
        }

        public bool HasBadWord(string realtext)
        {
            int index = 0;
            string text = realtext.ToLower();
            while (index < text.Length)
            {
                if (!firstCharCheck[text[index]])
                {
                    while (index < text.Length - 1 && !firstCharCheck[text[++index]]) ;
                }
                for (int j = 1; j <= Math.Min(maxLength, text.Length - index); j++)
                {
                    if (!allCharCheck[text[index + j - 1]])
                    {
                        break;
                    }

                    string sub = text.Substring(index, j);
                    if (wordList.Contains(sub) == true)
                    {
                        return true;
                    }
                }
                index++;
            }
            return false;
        }

        public string FilterBadWord(string realtext)
        {
            List<string> badWords = new List<string>();
            string finalText = realtext;
            if (!string.IsNullOrEmpty(finalText))
            {
                string text = realtext.ToLower();
                int index = 0;
                while (index < text.Length)
                {
                    if (!firstCharCheck[text[index]])
                    {
                        while (index < text.Length - 1 && !firstCharCheck[text[++index]]) ;
                    }
                    for (int j = 1; j <= Math.Min(maxLength, text.Length - index); j++)
                    {
                        if (!allCharCheck[text[index + j - 1]])
                        {
                            break;
                        }

                        string sub = text.Substring(index, j);
                        if (wordList.Contains(sub) == true)
                        {
                            badWords.Add(sub);
                        }
                    }
                    index++;
                }

                foreach (var item in badWords)
                {
                    string starChar = GetStarChar(item.Length);
                    //text = text.Replace(item, "*");
                    string badWord = ChangeBadWordsToRightCase(finalText, item);
                    if (!string.IsNullOrEmpty(badWord))
                    {
                        finalText = finalText.Replace(badWord, starChar);
                    }
                }
            }
            return finalText;
        }


        public int GetWordLen(string realword)
        {
            int len = 0;
            string word = realword.ToLower();
            for (int i = 0; i < word.Length; i++)
            {
                if ((int)word[i] > 127)
                {
                    len += 2;
                }
                else
                {
                    len += 1;
                }
            }
            return len;
        }

        //获取和badwords相同数量的星号
        private static string[] starArr = {"*", "**", "***", "****", "*****", "******", "*******", "********", "*********", "**********"};
      
        private static string GetStarChar(int length)
        {
            if (length <= 0)
            {
                return "";
            }
            if (length <= 10)
            {
                return starArr[length - 1];
            }
            char[] arr = new char[length];
            for (int i = 0; i < length; i++)
            {
                arr[i] = '*';
            }
            return new string(arr);
        }

        private static string ChangeBadWordsToRightCase(string realText, string badWord)
        {
            char[] realTextArr = realText.ToCharArray();
            char[] badWordArr = badWord.ToCharArray();
            string badWordsInCase = "";
            for (int i = 0; i <= realTextArr.Length - badWordArr.Length; i++)
            {
                int j = i;
                for (int k = 0; k < badWordArr.Length; k++)
                {
                    if (string.Compare(realTextArr[j].ToString(), badWordArr[k].ToString(), true) == 0)
                    {
                        badWordsInCase += realTextArr[j];
                        j++;
                        if (k == badWordArr.Length - 1)
                        {
                            return badWordsInCase;
                        }
                    }
                    else
                    {
                        badWordsInCase = "";
                        break;
                    }
                }
            }
            return badWordsInCase;
        }
    }
}
