using System;
using tasks;

namespace sTASKedit;

internal class TaskExpAnalyser
{
	private int pos;

	public char[] sentence;

	public TASK_EXPRESSION[] exp_arr;

	public bool Analyse(char[] szSentence)
	{
		pos = 0;
		sentence = szSentence;
		exp_arr = new TASK_EXPRESSION[0];
		return add();
	}

	private bool add()
	{
		if (!multiply())
		{
			return false;
		}
		while (sentence[pos] == '+' || sentence[pos] == '-')
		{
			TASK_EXPRESSION tASK_EXPRESSION = new TASK_EXPRESSION();
			tASK_EXPRESSION.type = 2;
			tASK_EXPRESSION.value = sentence[pos++];
			if (!multiply())
			{
				return false;
			}
			exp_arr = push_back(exp_arr, tASK_EXPRESSION);
		}
		return true;
	}

	private bool multiply()
	{
		if (!bracket())
		{
			return false;
		}
		while (sentence[pos] == '*' || sentence[pos] == '/')
		{
			TASK_EXPRESSION tASK_EXPRESSION = new TASK_EXPRESSION();
			tASK_EXPRESSION.type = 2;
			tASK_EXPRESSION.value = sentence[pos++];
			if (!bracket())
			{
				return false;
			}
			exp_arr = push_back(exp_arr, tASK_EXPRESSION);
		}
		return true;
	}

	private bool bracket()
	{
		if (sentence[pos] == '(')
		{
			pos++;
			if (!add())
			{
				return false;
			}
			if (sentence[pos++] != ')')
			{
				return false;
			}
			return true;
		}
		bool flag = false;
		if (sentence[pos] == '$')
		{
			pos++;
			flag = true;
		}
		if (sentence[pos] != '-' && !char.IsDigit(sentence[pos]))
		{
			return false;
		}
		TASK_EXPRESSION tASK_EXPRESSION = new TASK_EXPRESSION();
		tASK_EXPRESSION.type = ((!flag) ? 1 : 0);
		tASK_EXPRESSION.value = (int)atof(sentence, ref pos);
		exp_arr = push_back(exp_arr, tASK_EXPRESSION);
		return true;
	}

	private TASK_EXPRESSION[] push_back(TASK_EXPRESSION[] expArr, TASK_EXPRESSION exp)
	{
		TASK_EXPRESSION[] array = new TASK_EXPRESSION[expArr.Length + 1];
		for (int i = 0; i < expArr.Length; i++)
		{
			array[i] = new TASK_EXPRESSION();
			array[i].type = expArr[i].type;
			array[i].value = expArr[i].value;
		}
		array[expArr.Length] = new TASK_EXPRESSION();
		array[expArr.Length].type = exp.type;
		array[expArr.Length].value = exp.value;
		return array;
	}

	private float atof(char[] num, ref int index)
	{
		string text = "";
		if (num[index] == '-')
		{
			text += num[index];
			index++;
		}
		while (num[index] != '-' && num[index] != '+' && num[index] != '*' && num[index] != '/' && num[index] != '(' && num[index] != ')' && num[index] != 0)
		{
			text = ((num[index] == '.') ? (text + ",") : (text + num[index]));
			index++;
		}
		return Convert.ToSingle(text);
	}
}
