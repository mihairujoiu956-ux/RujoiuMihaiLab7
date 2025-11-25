using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace RujoiuMihaiLab7
{
    // public, ca să poată fi folosită din XAML
    public class ValidationBehaviour : Behavior<Editor>
    {
        protected override void OnAttachedTo(Editor editor)
        {
            base.OnAttachedTo(editor);
            editor.TextChanged += OnEntryTextChanged;
        }

        protected override void OnDetachingFrom(Editor editor)
        {
            base.OnDetachingFrom(editor);
            editor.TextChanged -= OnEntryTextChanged;
        }

        void OnEntryTextChanged(object sender, TextChangedEventArgs args)
        {
            var editor = (Editor)sender;

            if (string.IsNullOrEmpty(args.NewTextValue))
            {
                // roșu-maroniu, ceva gen #AA4A44
                editor.BackgroundColor = Color.FromRgba(170, 74, 68, 255);
            }
            else
            {
                editor.BackgroundColor = Color.FromRgba(255, 255, 255, 255);
            }
        }
    }
}
