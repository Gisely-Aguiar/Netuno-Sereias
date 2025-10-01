/*
 * Created by SharpDevelop.
 * User: aluno
 * Date: 29/08/2024
 * Time: 21:54
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Netuno_Sereias
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void Button1Click(object sender, EventArgs e)
		{
			float altura, largura, comprimento, volume, valFinal;
			//Coleta de dados:
			comprimento = float.Parse(textBox1.Text);
			largura = float.Parse(textBox2.Text);
			altura = float.Parse(textBox3.Text);
			
			volume = altura*largura*comprimento;
			label6.Text = volume.ToString();
			valFinal = (volume*49.99f) + 250;
			label11.Text = valFinal.ToString("C");
		}
	}
}
