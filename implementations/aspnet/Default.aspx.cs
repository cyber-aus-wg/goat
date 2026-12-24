using System;
using System.Web.UI;

namespace CyberAus.Goat
{
    /// <summary>
    /// The single Goat page. Signed-out and signed-in views, search, edit,
    /// upload, Eat and Logout controls. Page handlers use the same business
    /// operations as the API (T016/T020/T025 complete the controls).
    /// </summary>
    public partial class Default : Page
    {
        /// <summary>Native Eat button handler; wired in T020.</summary>
        protected void EatGoat_Click(object sender, EventArgs e)
        {
        }
    }
}