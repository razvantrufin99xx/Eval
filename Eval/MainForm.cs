/*
 * Created by SharpDevelop.
 * User: razvan
 * Date: 9/21/2025
 * Time: 4:49 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.ConstrainedExecution;
using System.Windows.Forms;

namespace Eval
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// : Add constructor code after the InitializeComponent() call.
			//
		}
		public int[] lsint = {0,1,2,3,4,5,6,7,8,9};
        public string[] lsintStr = { "0", "1", "2", "4","5","6","7","8","9" };
        public char[] lsintChar = { '0', '1', '2', '4', '5', '6', '7', '8', '9' };
        public int stoi(string s)
		{
			int x = -1;
			try{
				x = int.Parse(s);
			}catch{};
			if(x==-1){return -1;}
			return x;
		}
		public bool isin(ref string ss, ref int [] ls)
		{
			for(int i = 0 ; i < ls.Length ; i++)
			{
				
				if(ls[i]==stoi(ss)){return true;}
			}
			return false;
		}
        public bool isinSl(ref string ss, ref string[] ls)
        {
            for (int i = 0; i < ls.Length; i++)
            {

                if (ls[i] == ss) { return true; }
            }
            return false;
        }
        public double evaluate(string s, string datatype, string x)
		{
			double y = 0;
			string[] z = new string[100];
			int counter=0;
			string g="";
			for(int i = 0 ; i < s.Length ; i++)
			{
			
				g = s.Substring(i,1);
				if(isinSl(ref g, ref lsintStr) ==true)
				{
					z[i]=g;
					counter++;
					
				}
				
			}
			for(int i = 0 ; i < z.Length ; i++)
			{
				y += Math.Pow(stoi(z[i]),s.Length-i);
			}
			return y;
		}
	}
}
