namespace EmailClient.UI;

internal static class FormLayout
{
    public static void ArrangeOnResize(Control container, Action arrange)
    {
        container.HandleCreated += (_, _) => arrange();
        container.Resize += (_, _) =>
        {
            arrange();
            container.Invalidate();
        };
        arrange();
    }

    public static void CenterVertically(int height, int minimumTop, params Control[] controls)
    {
        foreach (Control control in controls)
        {
            control.Top = Math.Max(minimumTop, (height - control.Height) / 2);
        }
    }

    public static void ArrangeBanner(
        Panel banner, Panel icon, Label title, Label badge, Label? subtitle = null, Label? secondaryBadge = null)
    {
        ArrangeOnResize(banner, () =>
        {
            int height = banner.ClientSize.Height - 4;
            CenterVertically(height, 4, icon, title, badge);
            badge.Left = banner.ClientSize.Width - badge.Width - 18;

            if (subtitle is not null)
            {
                subtitle.Left = title.Right + 14;
                CenterVertically(height, 4, subtitle);
            }

            if (secondaryBadge is not null)
            {
                secondaryBadge.Left = badge.Left - secondaryBadge.Width - 10;
                CenterVertically(height, 4, secondaryBadge);
            }
        });
    }
}
