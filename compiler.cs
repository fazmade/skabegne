using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace skabegne
{
    internal class compiler
    {
        static string[] reservedkeywords = new string[] { "macro", "alias", "[", "]", "enable", "disable", "padnext", "paduntil", "skipto", "when", "whenn't", "insertfile" };
        public Form1 frontform;
        public void compile(string filecontents, string filelocation)
        {
            List<tokey> tokens = tokenize(filecontents, new List<string>(), Path.GetFileName(filelocation));
            //macro stuff
            Dictionary<string, textmacro> macros = new Dictionary<string, textmacro>();
            Dictionary<string, bool> flags = new Dictionary<string, bool>();
            List<string> alreadyinsertedfiles = new List<string>() { Path.GetFullPath(filelocation) };
            for (int i = 0; i < tokens.Count; i++)
            {
                string bitchtoken = tokens[i].contents;
                if (bitchtoken == "macro")
                {
                    int startindex = i;
                    i++;
                    tokey macrotoken = tokens[i];
                    if (reservedkeywords.Contains(macrotoken.contents))
                    {
                        addconsole(macrotoken + " uses a reserved keyword!");
                        continue;
                    }
                    i++;
                    List<string> parameters = new List<string>();
                    while (tokens[i].contents != "[")
                    {
                        if (i == tokens.Count)
                        {
                            addconsole("missing start of contents [ for macro " + macrotoken + "!");
                            break;
                        }
                        parameters.Add(tokens[i].contents);
                        i++;
                    }
                    i++;
                    int bracketindentation = 1;
                    List<tokey> macrocontents = new List<tokey>();
                    while (bracketindentation > 0)
                    {
                        if (i == tokens.Count)
                        {
                            addconsole("missing end of contents ] for macro " + macrotoken + "!");
                            break;
                        }
                        if (tokens[i].contents == "[")
                            bracketindentation++;
                        else if (tokens[i].contents == "]")
                        {
                            bracketindentation--;
                            if (bracketindentation == 0)
                                break;
                        }
                        tokey tock = new tokey(tokens[i]);
                        tock.origins.Insert(0, "macro " + macrotoken);
                        macrocontents.Add(tock);
                        i++;
                    }
                    if (macros.ContainsKey(macrotoken.contents))
                        macros.Remove(macrotoken.contents);
                    textmacro newmacro = new textmacro();
                    newmacro.contents = macrocontents.ToArray();
                    newmacro.parameternames = parameters.ToArray();
                    macros.Add(macrotoken.contents, newmacro);
                    tokens.RemoveRange(startindex, i - startindex + 1);
                    i = startindex - 1;
                }
                else if (bitchtoken == "alias")
                {
                    i++;
                    tokey macrotoken = tokens[i];
                    if (reservedkeywords.Contains(macrotoken.contents))
                    {
                        addconsole(macrotoken + " uses a reserved keyword!");
                        continue;
                    }
                    i++;
                    if (macros.ContainsKey(macrotoken.contents))
                        macros.Remove(macrotoken.contents);
                    textmacro newmacro = new textmacro();
                    tokey tock = new tokey(tokens[i]);
                    tock.origins.Insert(0, "macro " + macrotoken);
                    newmacro.contents = new tokey[] { tock };
                    newmacro.parameternames = new string[0];
                    macros.Add(macrotoken.contents, newmacro);
                    i -= 2;
                    tokens.RemoveRange(i, 3);
                    i--; //we reparse the next tokenz
                }
                else if (bitchtoken == "enable" || bitchtoken == "disable")
                {
                    i++;
                    tokey flagtoken = tokens[i];
                    if (reservedkeywords.Contains(flagtoken.contents))
                    {
                        addconsole(flagtoken + " uses a reserved keyword!");
                        continue;
                    }
                    if (flags.ContainsKey(flagtoken.contents))
                        flags[flagtoken.contents] = bitchtoken == "enable";
                    else
                        flags.Add(flagtoken.contents, bitchtoken == "enable");
                    i--;
                    tokens.RemoveRange(i, 2);
                    i--; //we reparse the next tokenz
                }
                else if (bitchtoken == "when" || bitchtoken == "whenn't")
                {
                    i++;
                    tokey flagtoken = tokens[i];
                    if (flags.ContainsKey(flagtoken.contents))
                    {
                        i++;
                        if (tokens[i].contents != "[")
                        {
                            addconsole(flagtoken + " does not have any contents!");
                            continue;
                        }
                        i++;
                        int endindex = i;
                        int bracketindentation = 1;
                        while (bracketindentation > 0)
                        {
                            if (endindex == tokens.Count)
                            {
                                addconsole("missing end of contents ] for macro " + flagtoken + "!");
                                break;
                            }
                            if (tokens[endindex].contents == "[")
                                bracketindentation++;
                            else if (tokens[endindex].contents == "]")
                            {
                                bracketindentation--;
                                if (bracketindentation == 0)
                                    break;
                            }
                            endindex++;
                        }
                        i -= 3; //AND WE'RE BACK!! to the when/whenn't
                        if (flags[flagtoken.contents] == (bitchtoken == "when")) //enabled
                        {
                            tokens.RemoveAt(endindex);
                            tokens.RemoveRange(i, 3);
                        }
                        else //disabled
                        {
                            tokens.RemoveRange(i, endindex - i + 1);
                        }
                        i--; //we reparse the next tokenz
                    }
                    else
                    {
                        addconsole("flag " + tokens[i].contents + " is undefined!");
                        continue;
                    }
                }
                else if (bitchtoken == "insertfile")
                {
                    tokey filepathtoken = tokens[i+1];
                    tokens.RemoveRange(i, 2);
                    string insertfilelocation = Path.Combine(Path.GetDirectoryName(filelocation), filepathtoken.contents);
                    string i_am_fully_annoyed_at_this_code_this_all_looks_like_fucking_shit_i_just_need_this_to_work_for_now = Path.GetFullPath(insertfilelocation);
                    if (alreadyinsertedfiles.Contains(i_am_fully_annoyed_at_this_code_this_all_looks_like_fucking_shit_i_just_need_this_to_work_for_now))
                    {
                        addconsole("cannot insert file " + filepathtoken.contents + " more than once! (this is to prevent recursion)");
                        continue;
                    }
                    List<tokey> EVENMORETOKENS = tokenize(File.ReadAllText(insertfilelocation), filepathtoken.origins, insertfilelocation);
                    tokens.InsertRange(i, EVENMORETOKENS);
                    i--;
                }
                else if (macros.ContainsKey(bitchtoken))
                {
                    textmacro da_macrew = macros[bitchtoken];
                    Dictionary<string, tokey> parameterreplacements = new Dictionary<string, tokey>();
                    foreach (string paramatar in da_macrew.parameternames)
                    {
                        parameterreplacements.Add(paramatar, tokens[i + 1]);
                        tokens.RemoveAt(i + 1);
                    }
                    List<tokey> newcontents = new List<tokey>();
                    foreach (tokey tokerttrjhjhfsd in da_macrew.contents)
                    {
                        tokey newtoken;
                        if (parameterreplacements.ContainsKey(tokerttrjhjhfsd.contents))
                        {
                            newtoken = new tokey(parameterreplacements[tokerttrjhjhfsd.contents]);
                            newtoken.origins.AddRange(tokerttrjhjhfsd.origins);
                        }
                        else
                            newtoken = new tokey(tokerttrjhjhfsd);
                        newtoken.origins.Insert(0, tokens[i].ToString());
                        newcontents.Add(newtoken);
                    }
                    tokens.RemoveAt(i);
                    tokens.InsertRange(i, newcontents);
                    i--; //we reparse the next tokenz
                }
            }
            outputtokens(tokens, filelocation);
        }
        void addconsole(string message)
        {
            frontform.addconsole(message);
        }
        List<tokey> tokenize(string filecontents, List<string> origins, string originfile)
        {
            List<tokey> tokens = new List<tokey>();
            //where the fuck is String.ReplaceLineEndings
            filecontents = filecontents.Replace("\r\n", "\n").Replace("\r", "\n"); //damn!
            string piece = string.Empty;
            bool comment = false;
            int line = 1;
            for (int i = 0; i < filecontents.Length; i++)
            {
                char curchar = filecontents[i];
                char nextchar = '\0';
                if (i + 1 != filecontents.Length)
                    nextchar = filecontents[i + 1];

                if (comment)
                {
                    if (curchar == '|' && nextchar == '|')
                    {
                        comment = false;
                        i++;
                    }
                    else if (curchar == '\n')
                    {
                        comment = false;
                        line++;
                    }
                }
                else if (curchar == '|' && nextchar == '|')
                {
                    potentiallypoptoken(ref piece, ref tokens, line, originfile, origins);
                    comment = true;
                }
                else if (curchar == ' ' || curchar == '\n')
                {
                    potentiallypoptoken(ref piece, ref tokens, line, originfile, origins);
                    if (curchar == '\n')
                        line++;
                }
                else
                    piece += curchar;
            }
            potentiallypoptoken(ref piece, ref tokens, line, originfile, origins);
            return tokens;
        }
        void potentiallypoptoken(ref string piece, ref List<tokey> tokens, int line, string originfile, List<string> origins)
        {
            if (string.IsNullOrWhiteSpace(piece))
            {
                if (piece != string.Empty)
                {
                    addconsole("nonempty not token thing what the FUCK!!! " + ((short)piece[0]));
                }
                return;
            }
            tokey newtoken = new tokey(piece.ToLowerInvariant(), new List<string>(origins));
            newtoken.origins.Insert(0, "line " + line + " in " + originfile);
            tokens.Add(newtoken);
            piece = string.Empty;
        }
        void outputtokens(List<tokey> tokens, string originallocation)
        {
            StringBuilder tempbuilder = new StringBuilder();
            foreach (tokey token in tokens)
            {
                tempbuilder.AppendLine(token.ToString());
            }
            string writefile = Path.ChangeExtension(originallocation, "txt");
            if (!File.Exists(writefile))
                File.Create(writefile).Dispose();
            File.WriteAllText(writefile, tempbuilder.ToString());
            addconsole("should've worked now");
        }
    }
    class tokey
    {
        public string contents;
        public List<string> origins;
        public tokey(string contents, List<string> origins)
        {
            this.contents = contents;
            this.origins = new List<string>(origins);
        }
        public tokey(tokey myclone)
        {
            contents = myclone.contents;
            origins = new List<string>(myclone.origins);
        }
        public override string ToString()
        {
            return contents + " { " + string.Join(" : ", origins) + " }";
        }
    }
    class textmacro
    {
        public tokey[] contents;
        public string[] parameternames;
    }
}
