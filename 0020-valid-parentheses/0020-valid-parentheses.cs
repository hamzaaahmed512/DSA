public class Solution
{
    public bool IsValid(string s)
    {
        Stack<char> str = new Stack<char>();

        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '(' || s[i] == '{' || s[i] == '[')
            {
                str.Push(s[i]);
            }
            else
            {
                if (str.Count == 0)
                    return false;

                if ((str.Peek() == '(' && s[i] == ')')
                    || (str.Peek() == '{' && s[i] == '}')
                    || (str.Peek() == '[' && s[i] == ']'))
                {
                    str.Pop();
                }
                else
                {
                    return false;
                }
            }
        }

        return str.Count == 0;
    }
}
