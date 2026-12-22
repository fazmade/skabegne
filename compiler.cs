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
        static string[] specialkewowrdsws = new string[] { "macro", "alias", "enable", "disable", "when", "whenn't", "insertfile" };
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
                if (specialkewowrdsws.Contains(tokens[i].contents))
                {
                    bool hascontents = (bitchtoken == "macro" || bitchtoken == "when" || bitchtoken == "whenn't");
                    int startindex = i;
                    i++;
                    tokey definitiontoken = tokens[i];
                    if (reservedkeywords.Contains(definitiontoken.contents))
                    {
                        addconsole(definitiontoken + " uses a reserved keyword!");
                        continue;
                    }
                    List<string> parameters = new List<string>();
                    List<tokey> contents = new List<tokey>();
                    if (hascontents)
                    {
                        i++;
                        while (tokens[i].contents != "[")
                        {
                            if (i == tokens.Count)
                            {
                                addconsole("missing start of contents [ for " + bitchtoken + " " + definitiontoken + "!");
                                break;
                            }
                            parameters.Add(tokens[i].contents);
                            i++;
                        }
                        i++;
                        int bracketindentation = 1;
                        while (bracketindentation > 0)
                        {
                            if (i == tokens.Count)
                            {
                                addconsole("missing end of contents ] for " + bitchtoken + " " + definitiontoken + "!");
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
                            //tock.origins.Insert(0, "macro " + definitiontoken);
                            contents.Add(tock);
                            i++;
                        }
                    }
                    else if (bitchtoken == "alias")
                    {
                        i++;
                        contents.Add(tokens[i]);
                    }
                    addconsole("~__~_~_~__~_~__~_~_~_~");
                    addconsole(definitiontoken.ToString());
                    addconsole(string.Join("~", parameters));
                    addconsole(string.Join("~", contents));
                    tokens.RemoveRange(startindex, i - startindex + 1);
                    switch (bitchtoken)
                    {
                        case "macro":
                        case "alias":
                            if (macros.ContainsKey(definitiontoken.contents))
                                macros.Remove(definitiontoken.contents);
                            textmacro newmacro = new textmacro();
                            newmacro.contents = contents.ToArray();
                            newmacro.parameternames = parameters.ToArray();
                            macros.Add(definitiontoken.contents, newmacro);
                            break;
                        case "enable":
                        case "disable":
                            if (flags.ContainsKey(definitiontoken.contents))
                                flags[definitiontoken.contents] = bitchtoken == "enable";
                            else
                                flags.Add(definitiontoken.contents, bitchtoken == "enable");
                            break;
                        case "when":
                        case "whenn't":
                            if (flags.ContainsKey(definitiontoken.contents))
                            {
                                if (flags[definitiontoken.contents] == (bitchtoken == "when"))
                                {
                                    tokens.InsertRange(startindex, contents);
                                }
                            }
                            else
                            {
                                addconsole("flag " + definitiontoken + " is undefined!");
                                continue;
                            }
                            break;
                        case "insertfile":
                            string insertfilelocation = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(filelocation), definitiontoken.contents));
                            if (alreadyinsertedfiles.Contains(insertfilelocation))
                            {
                                addconsole("cannot insert file " + definitiontoken.contents + " more than once! (this is to prevent recursion)");
                                continue;
                            }
                            alreadyinsertedfiles.Add(insertfilelocation);
                            List<tokey> EVENMORETOKENS = tokenize(File.ReadAllText(insertfilelocation), definitiontoken.origins, Path.GetFileName(insertfilelocation));
                            tokens.InsertRange(startindex, EVENMORETOKENS);
                            break;
                    }
                    i = startindex - 1;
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
                    i--;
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
