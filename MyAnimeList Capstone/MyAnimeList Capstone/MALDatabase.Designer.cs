namespace MyAnimeList_Capstone
{
    partial class MALDatabase
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listView1 = new ListView();
            clmTitle = new ColumnHeader();
            clmStartDate = new ColumnHeader();
            clmEndDate = new ColumnHeader();
            clmGenre = new ColumnHeader();
            clmRating = new ColumnHeader();
            clmMean = new ColumnHeader();
            SuspendLayout();
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { clmTitle, clmStartDate, clmEndDate, clmGenre, clmMean, clmRating });
            listView1.Location = new Point(12, 12);
            listView1.Name = "listView1";
            listView1.Size = new Size(704, 229);
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // clmTitle
            // 
            clmTitle.Text = "Title";
            clmTitle.Width = 180;
            // 
            // clmStartDate
            // 
            clmStartDate.Text = "Start Date";
            clmStartDate.Width = 100;
            // 
            // clmEndDate
            // 
            clmEndDate.Text = "End Date";
            clmEndDate.Width = 100;
            // 
            // clmGenre
            // 
            clmGenre.Text = "Genre";
            clmGenre.Width = 120;
            // 
            // clmRating
            // 
            clmRating.DisplayIndex = 4;
            clmRating.Text = "Rating";
            clmRating.Width = 100;
            // 
            // clmMean
            // 
            clmMean.DisplayIndex = 5;
            clmMean.Text = "Mean Score";
            clmMean.Width = 100;
            // 
            // MALDatabase
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(724, 450);
            Controls.Add(listView1);
            Name = "MALDatabase";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private ListView listView1;
        private ColumnHeader clmTitle;
        private ColumnHeader clmStartDate;
        private ColumnHeader clmEndDate;
        private ColumnHeader clmGenre;
        private ColumnHeader clmRating;
        private ColumnHeader clmMean;
    }
}
