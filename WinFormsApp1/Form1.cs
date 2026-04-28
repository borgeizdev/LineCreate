 * Colegio Técnico Antônio Teixeira Fernandes (Univap)
 * Curso Técnico em Informática - Data de Entrega: 28/04/2026
 * Autores do Projeto: Guilherme Cordeiro Cândido 
 *   
 * Turma: 3J
 * Atividade Proposta em aula
 * 
 * ******************************************************************/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
	public partial class Form1 : Form
	{
		private Point primeiroClique;
		private Point segundoClique;
		private bool primeiroClicouRegistrado = false;

		private List<(Point p1, Point p2, Color cor)> retas = new List<(Point, Point, Color)>();

		public Form1()
		{
			InitializeComponent();
			this.WindowState = FormWindowState.Maximized;
			this.BackColor = Color.White;
		}

	
		public Color criaCor(int r, int g, int b)
		{
			Color cor = new Color();
			cor = Color.FromArgb(r, g, b);
			return cor;
		}

		public Pen criaCaneta(int r, int g, int b)
		{
			Pen caneta = new Pen(criaCor(r, g, b), 2);
			return caneta;
		}

		public void pintaReta(PaintEventArgs e, Pen caneta, int x1, int y1, int x2, int y2)
		{
			e.Graphics.DrawLine(caneta, x1, y1, x2, y2);
		}

		public void pintaPonto(PaintEventArgs e, Pen caneta, int x, int y)
		{
			e.Graphics.DrawLine(caneta, x, y, x + 1, y);
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			comboCores.Items.Add("Red");
			comboCores.Items.Add("Green");
			comboCores.Items.Add("Blue");
			comboCores.Items.Add("Cyan");
			comboCores.Items.Add("Magenta");
			comboCores.Items.Add("Yellow");
			comboCores.Items.Add("Black");

			comboCores.SelectedIndex = 0;

			comboCores.Left = (this.ClientSize.Width - comboCores.Width) / 2;
			comboCores.Top = 20;
		}

		private void Form1_MouseClick(object sender, MouseEventArgs e)
		{
			if (comboCores.SelectedItem == null) return;

			if (!primeiroClicouRegistrado)
			{
				primeiroClique = new Point(e.X, e.Y);
				primeiroClicouRegistrado = true;
			}
			else
			{
				segundoClique = new Point(e.X, e.Y);

				string corSelecionada = comboCores.SelectedItem.ToString();
				int r = 0, g = 0, b = 0;

				if (corSelecionada == "Red") { r = 255; g = 0; b = 0; }
				else if (corSelecionada == "Green") { r = 0; g = 255; b = 0; }
				else if (corSelecionada == "Blue") { r = 0; g = 0; b = 255; }
				else if (corSelecionada == "Cyan") { r = 0; g = 255; b = 255; }
				else if (corSelecionada == "Magenta") { r = 255; g = 0; b = 255; }
				else if (corSelecionada == "Yellow") { r = 255; g = 255; b = 0; }
				else if (corSelecionada == "Black") { r = 0; g = 0; b = 0; }

				Color corReta = criaCor(r, g, b);
				retas.Add((primeiroClique, segundoClique, corReta));

				primeiroClicouRegistrado = false;
				this.Invalidate();
			}
		}

		private void Form1_Paint(object sender, PaintEventArgs e)
		{
			foreach (var (p1, p2, cor) in retas)
			{
				Pen caneta = new Pen(cor, 2);
				pintaReta(e, caneta, p1.X, p1.Y, p2.X, p2.Y);
				caneta.Dispose();
			}
		}
	}
}
