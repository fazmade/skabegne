using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace skabegne
{
    internal class compiler
    {
        static string[] reservedkeywords = new string[] { "macro", "alias", "[", "]", "enable", "disable", "padtonext", "paduntil", "skipto", "when", "whenn't", "insertfile", "protect", "contratect", "+", "-", "undef", "stopandoutput", "setstatic", "setdynamic", "consoleout" };
        static string[] specialkewowrdsws = new string[] { "macro", "alias", "enable", "disable", "when", "whenn't", "insertfile", "protect", "contratect", "undef", "setstatic", "setdynamic", "consoleout" };
        public static Form1 frontform;
        public void compile(string filecontents, string filelocation, int outputting)
        {
            List<tokey> tokens = tokenize(filecontents, new List<string>(), Path.GetFileName(filelocation));
            if (outputting == 1)
            {
                outputtokens(tokens, filelocation);
                return;
            }
            //macro stuff
            Dictionary<string, textmacro> macros = new Dictionary<string, textmacro>();
            Dictionary<string, bool> flags = new Dictionary<string, bool>();
            List<string> protection = new List<string>();
            List<string> dyanmic = new List<string>();
            List<string> alreadyinsertedfiles = new List<string>() { Path.GetFullPath(filelocation) };
            int contentindentation = 0;
            for (int i = 0; i < tokens.Count; i++)
            {
                string bitchtoken = tokens[i].contents;
                if (specialkewowrdsws.Contains(tokens[i].contents) && contentindentation == 0)
                {
                    bool hascontents = (bitchtoken == "macro" || bitchtoken == "when" || bitchtoken == "whenn't" || bitchtoken == "consoleout");
                    int startindex = i;
                    int endindex = int.MaxValue;
                    if (bitchtoken != "consoleout")
                        i++;
                    tokey definitiontoken = tokens[i];
                    List<string> parameters = new List<string>();
                    List<tokey> contents = new List<tokey>();
                    if (hascontents)
                    {
                        i++;
                        while (tokens[i].contents != "[" && tokens[i].contents != "|")
                        {
                            if (i == tokens.Count)
                            {
                                addconsole("missing start of contents for " + bitchtoken + " " + definitiontoken + "!");
                                break;
                            }
                            parameters.Add(tokens[i].contents);
                            i++;
                        }
                        int bracketindentation = 1;
                        if (tokens[i].contents == "|")
                        {
                            endindex = i;
                            i = startindex - 2;
                            while (bracketindentation > 0)
                            {
                                if (i == tokens.Count)
                                {
                                    addconsole("missing end of contents for " + bitchtoken + " " + definitiontoken + "!");
                                    break;
                                }
                                if (tokens[i].contents == "]")
                                    bracketindentation++;
                                else if (tokens[i].contents == "[")
                                {
                                    bracketindentation--;
                                    if (bracketindentation == 0)
                                        break;
                                }
                                tokey tock = new tokey(tokens[i]);
                                //tock.origins.Insert(0, "macro " + definitiontoken);
                                contents.Insert(0, tock);
                                i--;
                            }
                            startindex = i;
                        }
                        else
                        {
                            i++;
                            while (bracketindentation > 0)
                            {
                                if (i == tokens.Count)
                                {
                                    addconsole("missing end of contents for " + bitchtoken + " " + definitiontoken + "!");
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
                    }
                    else if (bitchtoken == "alias")
                    {
                        i++;
                        contents.Add(tokens[i]);
                    }
                    if (endindex == int.MaxValue)
                        endindex = i;
                    tokens.RemoveRange(startindex, endindex - startindex + 1);
                    i = startindex - 1;
                    if (reservedkeywords.Contains(definitiontoken.contents) && bitchtoken != "consoleout")
                    {
                        addconsole(definitiontoken + " uses a reserved keyword!");
                        continue;
                    }
                    switch (bitchtoken)
                    {
                        case "macro":
                        case "alias":
                            if (protection.Contains(definitiontoken.contents))
                            {
                                addconsole(definitiontoken + " is protected and cannot be changed!");
                                break;
                            }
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
                            List<tokey> EVENMORETOKENS = tokenize(File.ReadAllText(insertfilelocation), definitiontoken.origins, definitiontoken.contents);
                            tokens.InsertRange(startindex, EVENMORETOKENS);
                            break;
                        case "protect":
                            protection.Add(definitiontoken.contents);
                            break;
                        case "contratect":
                            if (protection.Contains(definitiontoken.contents))
                                protection.Remove(definitiontoken.contents);
                            break;
                        case "undef":
                            if (protection.Contains(definitiontoken.contents))
                            {
                                addconsole(definitiontoken + " is protected and cannot be undefined!");
                                break;
                            }
                            if (macros.ContainsKey(definitiontoken.contents))
                                macros.Remove(definitiontoken.contents);
                            break;
                        case "setdynamic":
                            dyanmic.Add(definitiontoken.contents);
                            break;
                        case "setstatic":
                            if (dyanmic.Contains(definitiontoken.contents))
                                dyanmic.Remove(definitiontoken.contents);
                            break;
                        case "consoleout":
                            StringBuilder fuckyoubaltimore = new StringBuilder();
                            foreach (tokey f in contents)
                            {
                                fuckyoubaltimore.Append(f.contents);
                                fuckyoubaltimore.Append(" ");
                            }
                            addconsole(fuckyoubaltimore.ToString());
                            break;
                    }
                }
                else if (bitchtoken == "[")
                    contentindentation++;
                else if (bitchtoken == "]")
                    contentindentation--;
                else if (bitchtoken == "stopandoutput")
                {
                    outputtokens(tokens, filelocation);
                    return;
                }
                else if (macros.ContainsKey(bitchtoken))
                {
                    if (contentindentation != 0 && !dyanmic.Contains(bitchtoken))
                        continue;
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
            if (outputting == 2)
            {
                outputtokens(tokens, filelocation);
                return;
            }
            //uhh the padding stuff
            int fileposition = 0;
            Dictionary<string, int> labulars = new Dictionary<string, int>();
            for (int i = 0; i < tokens.Count; i++)
            {
                string woweez = tokens[i].contents;
                if (woweez.EndsWith(":"))
                {
                    string name = woweez.Substring(0, woweez.Length-1);
                    labulars.Add(name, fileposition);
                    tokens.RemoveAt(i);
                    i--;
                }
                else if (woweez == "padtonext" || woweez == "paduntil")
                {
                    int addlength = fileposition % 256;
                    tokey basetoken = tokens[i];
                    tokens.RemoveAt(i);
                    if (woweez == "paduntil")
                    {
                        int irequest /*<- that's a þaldi reference*/ = int.Parse(tokens[i].contents);
                        tokens.RemoveAt(i);
                        int curpagenum = fileposition >> 8;
                        if (irequest < curpagenum)
                            addconsole(basetoken + " already passed " + irequest + " page!");
                        else
                            addlength += 256 * (irequest - curpagenum);
                    }
                    basetoken.contents = " ";
                    for (int jj = 0; jj < addlength; jj++)
                    {
                        tokens.Insert(fileposition, basetoken);
                    }
                    i--;
                }
                else if (woweez == "skipto")
                {
                    tokens.RemoveAt(i);
                    int irequest /*<- that's a þaldi reference*/ = int.Parse(tokens[i].contents);
                    if (irequest * 256 < fileposition)
                        addconsole(tokens[i - 1] + " already passed page " + irequest + "!");
                    else
                        fileposition = irequest * 256;
                    tokens.RemoveAt(i);
                    i--;
                }
                else if (woweez == "+" || woweez == "-")
                    i++; //skip next number
                else if (woweez.StartsWith("%") || woweez.StartsWith("##"))
                    fileposition += 2;
                else
                    fileposition++;
            }
            if (outputting == 3)
            {
                outputtokens(tokens, filelocation);
                return;
            }
            List<numberwithtype> filedata = new List<numberwithtype>();
            fileposition = 0;
            for (int i = 0; i < tokens.Count; i++)
            {
                string woweez = tokens[i].contents;
                if (woweez == "+" || woweez == "-")
                {
                    numberwithtype add = parsenum(tokens[i+1].contents, labulars, fileposition);
                    if (woweez == "-")
                        add.number = -add.number;
                    filedata[i-1].number += add.number;
                    i++; //skip next number
                }
                else
                {
                    numberwithtype ass = parsenum(tokens[i].contents, labulars, fileposition);
                    if (ass.bipe == numberwithtype.numtype.byte_but_theres_two_of_them)
                        fileposition += 2;
                    else
                        fileposition++;
                    filedata.Add(ass);
                }
            }
            List<byte> outputdata = new List<byte>();
            for (int i = 0; i < filedata.Count; i++)
            {
                outputdata.AddRange(filedata[i].getasbyte());
            }
            //actual file processing
            string writefile = Path.ChangeExtension(filelocation, "bin");
            if (!File.Exists(writefile))
                File.Create(writefile).Dispose();
            File.WriteAllBytes(writefile, outputdata.ToArray());
            addconsole("output to " + writefile);
        }
        public static byte topbyte(int jumbo) => (byte)((jumbo >> 8) & 255);
        public static byte bottombyte(int josh) => (byte)(josh & 255);
        public static int goodmod(int a, int modulate)
        {
            if (a < 0)
                return (a % modulate) + modulate;
            return a % modulate;
        }
        public static void addconsole(string message)
        {
            frontform.addconsole(message);
        }
        numberwithtype parsenum(string input, Dictionary<string, int> labulars, int curfilepos)
        {
            if (input.StartsWith("#"))
            {
                if (int.TryParse(input.Substring(1), out int res))
                    return new numberwithtype(res, numberwithtype.numtype.bite);
                else
                {
                    addconsole("cannot parse " + input + " as integer!");
                    return new numberwithtype(0, numberwithtype.numtype.bite);
                }
            }
            else if (input.StartsWith("##"))
            {
                if (int.TryParse(input.Substring(2), out int res))
                    return new numberwithtype(res, numberwithtype.numtype.byte_but_theres_two_of_them);
                else
                {
                    addconsole("cannot parse " + input + " as integer!");
                    return new numberwithtype(0, numberwithtype.numtype.byte_but_theres_two_of_them);
                }
            }
            else if (input.StartsWith("%"))
            {
                if (labulars.ContainsKey(input.Substring(1)))
                    return new numberwithtype(labulars[input.Substring(1)], numberwithtype.numtype.byte_but_theres_two_of_them);
                else
                {
                    addconsole("label " + input + " doesn't exist!");
                    return new numberwithtype(0, numberwithtype.numtype.byte_but_theres_two_of_them);
                }
            }
            else if (input.StartsWith("*"))
            {
                if (labulars.ContainsKey(input.Substring(1)))
                    return new numberwithtype(labulars[input.Substring(1)] - curfilepos, numberwithtype.numtype.this_one_can_be_negative);
                else
                {
                    addconsole("label " + input + " doesn't exist!");
                    return new numberwithtype(0, numberwithtype.numtype.this_one_can_be_negative);
                }
            }
            else if (input.StartsWith("&"))
            {
                int result = 0;
                int bitcount = 0;
                for (int j = 1; j < input.Length; j++)
                {
                    char jumbojosh = input[j];
                    if (jumbojosh == '_')
                        continue;
                    result <<= 1;
                    if (jumbojosh == '1')
                    {
                        result |= 1;
                        bitcount++;
                    }
                    else if (jumbojosh != '0')
                        bitcount++;
                    else
                        addconsole(input + " contains invalid character '" + jumbojosh.ToString() + "' !");
                }
                if (bitcount > 8)
                    return new numberwithtype(result, numberwithtype.numtype.byte_but_theres_two_of_them);
                else
                    return new numberwithtype(result, numberwithtype.numtype.bite);
            }
            else if (input.StartsWith("$"))
            {
                if (int.TryParse(input.Substring(1), System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out int res))
                    return new numberwithtype(res, numberwithtype.numtype.bite);
                else
                {
                    addconsole("cannot parse " + input + " as integer!");
                    return new numberwithtype(0, numberwithtype.numtype.bite);
                }
            }
            else
            {
                addconsole("cannot parse " + input + "!");
                return new numberwithtype(0, numberwithtype.numtype.bite);
            }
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
                    if (curchar == '~' && nextchar == '~')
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
                else if (curchar == '~' && nextchar == '~')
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
            if (origins.Count == 1)
                return contents + " " + origins[0];
            else
                return contents + " { " + string.Join(" : ", origins) + " }";
        }
    }
    class textmacro
    {
        public tokey[] contents;
        public string[] parameternames;
    }
    class numberwithtype
    {
        public int number;
        public numtype bipe;
        public enum numtype
        {
            bite,
            byte_but_theres_two_of_them,
            this_one_can_be_negative
        }
        public numberwithtype(int number, numtype bipe)
        {
            this.number = number;
            this.bipe = bipe;
        }
        public byte[] getasbyte()
        {
            switch (bipe)
            {
                case numtype.bite:
                    if (number < 0 || number > 255)
                        compiler.addconsole("resultant number " + number + " does not fit as a byte!");
                    number = compiler.goodmod(number, 256);
                    return new byte[1] { (byte)number };

                case numtype.byte_but_theres_two_of_them:
                    if (number < 0 || number > 65535)
                        compiler.addconsole("resultant number " + number + " does not fit as 2 bytes!");
                    number = compiler.goodmod(number, 65536);
                    return new byte[2] { compiler.topbyte(number), compiler.bottombyte(number) };

                case numtype.this_one_can_be_negative:
                    if (number < -128 || number > 127)
                        compiler.addconsole("resultant number " + number + " does not fit as a signed byte!");
                    if (number < 0)
                        number = 256 + number;
                    number = compiler.goodmod(number, 256);
                    return new byte[1] { (byte)number };
            }

            return new byte[1] { byte.MinValue };
        }
    }
}
