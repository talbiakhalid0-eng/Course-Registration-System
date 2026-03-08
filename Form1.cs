using System;
using System.Windows.Forms;

namespace Course_Registration_System
{
	public partial class Form1 : Form
	{
		int creditPerCourse = 3;

		public Form1()
		{
			InitializeComponent();
		}

		// Show Selected Courses
		private void btnShow_Click(object sender, EventArgs e)
		{
			if (clbCourses.CheckedItems.Count == 0)
			{
				MessageBox.Show("No course selected");
				return;
			}

			string courses = "";

			foreach (var item in clbCourses.CheckedItems)
			{
				courses += item.ToString() + "\n";
			}

			MessageBox.Show(courses, "Selected Courses");
		}

		// Remove Selected Courses
		private void btnRemove_Click(object sender, EventArgs e)
		{
			while (clbCourses.CheckedItems.Count > 0)
			{
				clbCourses.Items.Remove(clbCourses.CheckedItems[0]);
			}

			UpdateTotals();
		}

		// Clear All (Uncheck)
		private void btnClear_Click(object sender, EventArgs e)
		{
			for (int i = 0; i < clbCourses.Items.Count; i++)
			{
				clbCourses.SetItemChecked(i, false);
			}

			UpdateTotals();
		}

		// Submit Button
		private void btnSubmit_Click(object sender, EventArgs e)
		{
			UpdateTotals();
			MessageBox.Show("Registration Submitted!");
		}

		// Update Labels
		private void UpdateTotals()
		{
			int totalCourses = clbCourses.CheckedItems.Count;
			int totalCredits = totalCourses * creditPerCourse;

			lblTotalCourses.Text = "Total Courses: " + totalCourses;
			lblTotalCredits.Text = "Total Credit Hours: " + totalCredits;
		}
	}
}
