namespace MaCapture;

sealed partial class Workshop
{
    void Help(Window owner)
    {
        bool reporting = false;
        long start = Stopwatch.GetTimestamp();
        var focus = Keyboard.FocusedElement as TextBox ?? priorFocus ?? Keyboard.FocusedElement;
        priorFocus = null;
        var help = new Window
        {
            Topmost = owner.Topmost,
            Title = "Ma Capture · Aide",
            Width = 640,
            Height = Math.Min(620, SystemParameters.WorkArea.Height),
            MinWidth = 392,
            MinHeight = 390,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Background = BrushOf("#f7f8fd"),
            FontFamily = new("Segoe UI"),
            ShowInTaskbar = true
        };
        var tabs = new UniformGrid { Rows = 1 };
        var content = Stack();
        var scroll = Scroll(content);
        string[] labels = ["Présentation", "Raccourcis", "Version", "Outils"];
        var feedback = Label("", 12, Violet, Semi);
        void Paragraph(string message)
        {
            var p = Label(message, 14, "#465471");
            p.LineHeight = 22;
            p.TextWrapping = TextWrapping.Wrap;
            content.Children.Add(p.Pad(0, 0, 0, 14));
        }
        void ButtonLine(string label, Action click, bool primary = false)
        {
            content.Children.Add(ActionButton(label, click, primary).Pad(0, 0, 0, 7));
        }
        void Copy(string text)
        {
            long timestamp = Stopwatch.GetTimestamp();
            try
            {
                Clipboard.SetText(text);
                feedback.Text = "Écriture acceptée par Windows · collage non vérifié.";
                log.Check("copie technique", "écriture acceptée", "acceptée, collage inconnu", true, "écriture acceptée", timestamp);
            }
            catch (Exception e)
            {
                feedback.Text = "Presse-papiers indisponible. Réessaie.";
                log.Check("copie technique", "écriture acceptée", "refus", false, "texte préparé", timestamp, cause: e);
            }
        }
        void Report()
        {
            var until = DateTime.UtcNow;
            var frozen = log.Read(until);
            content.Children.Clear();
            feedback.Text = "";
            scroll.ScrollToHome();
            Paragraph("My Tickets · transfert manuel uniquement. Rien n’est envoyé. Évite les données privées.");
            var expected = Input("Attendu", "", "Résultat attendu", true);
            var actual = Input("Constat", "", "Résultat constaté", true);
            content.Children.Add(Field(expected, 58).Pad(0, 0, 0, 6));
            content.Children.Add(Field(actual, 58).Pad(0, 0, 0, 6));
            var traces = new CheckBox { Content = "Inclure les deux minutes précédant le clic", IsChecked = true };
            content.Children.Add(traces.Pad(0, 4, 0, 8));
            var preview = Input("Contenu exact", "", "", true);
            preview.IsReadOnly = true;
            void Refresh()
            {
                preview.Text = $"My Tickets · Ma Capture {Journal.Version} · Windows · {log.Mode}\r\nSources {Journal.Revision}\r\nAttendu — {expected.Text}\r\nConstat — {actual.Text}"
                    + (traces.IsChecked == true ? $"\r\nTraces avant {until:O}\r\n{frozen}" : "");
            }
            Refresh();
            expected.TextChanged += (_, _) => Refresh();
            actual.TextChanged += (_, _) => Refresh();
            traces.Checked += (_, _) => Refresh();
            traces.Unchecked += (_, _) => Refresh();
            content.Children.Add(Field(preview, 130).Pad(0, 0, 0, 9));
            ButtonLine("Copier le signalement", () => Copy(preview.Text), true);
            ButtonLine("Annuler", CancelReport);
            reporting = true;
            tabs.IsEnabled = false;
            expected.Focus();
        }
        void CancelReport()
        {
            long timestamp = Stopwatch.GetTimestamp();
            tabs.IsEnabled = true;
            reporting = false;
            Select(3);
            help.UpdateLayout();
            bool ok = help.IsVisible && tabs.IsEnabled && content.Children.OfType<Button>().Any(b => b.IsVisible);
            log.Check("annulation signalement", "retour sans transfert", ok ? "outils visibles, aucun envoi" : "outils absents", ok, "aperçu fermé", timestamp, true);
        }
        void Select(int index)
        {
            content.Children.Clear();
            feedback.Text = "";
            scroll.ScrollToHome();
            for (int i = 0; i < 4; i++)
            {
                var b = (Button)tabs.Children[i];
                b.Background = BrushOf(index == i ? "#ece5ff" : "Transparent");
                b.Content = Label($"{i + 1}  {labels[i]}", 12, index == i ? Violet : Ink, Bold);
            }
            tabs.Children[index].Focus();
            content.Children.Add(Label(labels[index], 19, "#20355c", Bold).Pad(0, 0, 0, 12));
            switch (index)
            {
                case 0:
                    Paragraph(shortcutStatus + (registered ? " Depuis une autre application, rappelle le bandeau sans lancer de capture. Échap revient à la vue précédente." : " Utilise les boutons du bandeau pour choisir le mode de capture."));
                    Paragraph("En mode normal, ouvre ZIP dans Édition ou Bibliothèque. Sauvegarder crée une archive vérifiée du catalogue et des images. Restaurer remplace toute la bibliothèque après confirmation. Les changements plus récents seront perdus. Garde le ZIP original créé par Ma Capture, sans le recompresser.");
                    Paragraph("Avant ces opérations, Enregistrer inclut tes modifications dans la bibliothèque actuelle. Ne pas enregistrer les abandonne. Annuler conserve le travail et interrompt la commande. Aucun brouillon ni journal ne figure dans le ZIP.");
                    Paragraph("Ma Capture réunit les outils pour annoter et retrouver tes captures. Depuis le bandeau, ouvre Bibliothèque. Passe de Mosaïque à Liste, puis à Édition. + Nouvelle capture ramène au bandeau depuis la bibliothèque ou l’éditeur, sans prendre d’image.");
                    Paragraph("Trace un rectangle dans les deux sens sur l’écran voulu, jusqu’aux bords. Il reste sur l’écran de départ. Clique sur une fenêtre dégagée pour prendre sa partie visible sur l’écran cliqué. Plein écran prend l’écran unique immédiatement ou te laisse cliquer sur celui à capturer.");
                    Paragraph("Réduire (−) garde ton travail dans la barre des tâches. Fermer (×) demande de quitter. Si Ctrl + Alt + C est actif, il rappelle Ma Capture déjà ouverte, même réduite. Échap sur le bandeau rappelé retrouve la vue précédente.");
                    Paragraph("Choisis un outil, une couleur et une épaisseur, puis glisse sur l’image. Pour les traits et contours, choisis 2, 4 (par défaut), 7, 10, 15, 20 ou 30 pixels de l’original. Avec Sélection, clique sur un objet pour ajuster son style. Pour écrire sur la prise, choisis Texte et clique sur l’image. Le champ Commentaire appartient à la fiche documentaire.");
                    Paragraph("En mode normal, ouvre Exporter puis choisis PNG (par défaut, sans perte) ou JPEG. Windows te propose un nom tiré du titre et confirme le remplacement. Ma Capture ne garde aucun lien avec le fichier.");
                    Paragraph("Copier l’image, dans ce menu ou au-dessus de la prise, permet de coller dans un autre logiciel. Export et copie valident le texte en cours et incluent toutes les annotations, même hors écran, à la taille originale. La fiche reste à enregistrer séparément.");
                    Paragraph("Enregistre aussitôt ou complète la fiche plus tard. Un titre vide reprend la date et l’heure de la prise, visibles dans Infos. Seules les annotations apparaissent sur la miniature enregistrée. Le PNG reste intact.");
                    Paragraph("En mode normal, choisis ou crée une catégorie dans Documentation. Non classée la retire. Saisis les tags séparés par des virgules. Flèche bas propose les tags enregistrés. Pour retirer un tag, efface son nom. Les espaces aux extrémités des noms sont ignorés. La casse et les accents distinguent les noms.");
                    Paragraph("Dans Bibliothèque, clique sur le titre ou la miniature, ou double-clique sur la carte ou la ligne. Le menu (…) permet aussi d’ouvrir la fiche. La liste donne les dimensions en pixels et la taille du PNG original. Un aperçu absent sera recréé à la prochaine sauvegarde de modifications.");
                    Paragraph("Recherche une expression dans le titre, la description ou le commentaire. Les majuscules sont ignorées, les accents comptent. Combine un tag avec une catégorie, Favoris ou À classer (sans catégorie, même avec des tags). Les compteurs à gauche concernent toute la bibliothèque.");
                    Paragraph("Trie par date ou titre. La vue change sans perdre la recherche. Réinitialiser affiche toutes les captures, les plus récentes en premier. Clique sur l’étoile pour ajouter ou retirer cette seule capture des favoris, sans ouvrir l’éditeur.");
                    Paragraph("Crée une catégorie avec + ou un tag dans Tous les tags. Pour renommer une catégorie, sélectionne-la puis clique sur le crayon. Pour un tag, sélectionne-le puis rouvre son menu. Les fiches restent associées. Un nom déjà pris est refusé.");
                    Paragraph("Avant de quitter ou de changer de capture, Enregistrer poursuit après vérification. Si l’écriture échoue, reste dans l’éditeur et réessaie. Ne pas enregistrer abandonne le travail en cours et conserve la dernière fiche enregistrée. Annuler te rend la main.");
                    Paragraph("Supprimer dans Édition ou Actions (…) en Mosaïque ou en Liste demande confirmation avant de retirer définitivement une seule fiche et son image. Les tags et les catégories restent disponibles. Pour une prise jamais enregistrée, choisis Ne pas enregistrer pour l’abandonner.");
                    Paragraph("La fiche et les annotations validées sont protégés après une courte pause. À la reprise, Annuler garde le travail ouvert. Ne pas enregistrer abandonne le brouillon. Si le nettoyage échoue après validation, réessaie Enregistrer. Au démarrage, Ma Capture contrôle les références et retire les fiches ou images isolées après avoir identifié le travail en cours.");
                    Paragraph("Enregistrer valide la capture retrouvée. Si une écriture a été interrompue, vérifie le contenu proposé. Si une base est indisponible, rétablis son accès puis réessaie depuis le bandeau.");
                    if (demo)
                    {
                        Paragraph("En démonstration, Enregistrer garde les exemples en mémoire jusqu’à la fermeture. La relance réinitialise les dix exemples.");
                        Paragraph("La démo ne capture jamais le bureau et simule les sorties d’image. Le diagnostic local est actif.");
                    }
                    break;
                case 1:
                    Paragraph(shortcutStatus + (registered
                        ? " Le bandeau apparaît sans prendre d’image. Échap te ramène à ta fiche ou à la bibliothèque. Si tu choisis une nouvelle prise, tu peux enregistrer tes modifications, les abandonner ou annuler. Termine d’abord tout dialogue ou sélection."
                        : demo ? " La démonstration ne réserve aucun raccourci." : " Utilise le bandeau manuel. Pour réessayer, relance Ma Capture une fois la combinaison libre."));
                    Paragraph("Dans Édition ou Bibliothèque, Ctrl + N demande une nouvelle capture et protège ton travail avant de revenir au bandeau. Alt + F4 demande la fermeture. Dans une confirmation, Tab change de bouton, Entrée valide le choix et Échap ou Alt + F4 annule.");
                    Paragraph("Entrée ou un clic hors du texte valide la saisie. Échap abandonne la saisie ou le geste en cours. Ctrl + S valide le texte et enregistre la capture. Échap dans la confirmation garde le brouillon ouvert.");
                    Paragraph("Depuis le bandeau, clique sur un mode pour lancer la prise. Échap ou clic droit annule la sélection. Sur l’image, la molette défile verticalement. Alt + molette défile horizontalement (haut vers la gauche, bas vers la droite). Ctrl + molette zoome sous le pointeur. Tu peux aussi utiliser + et −. Clique sur le pourcentage pour revenir à la taille réelle (100 %), sur Adapter pour suivre la fenêtre.");
                    Paragraph("F1 ouvre cette aide. Utilise 1 à 4 ou le pavé numérique pour choisir une rubrique. Tab avance, Maj + Tab recule. Échap annule le signalement ou ferme l’aide. Win + Maj + S reste à Windows.");
                    Paragraph("Déplace la fenêtre par son en-tête. Le bouton Agrandir / Restaurer ou un double-clic dans l’en-tête change la taille de la fenêtre en laissant la barre des tâches accessible. Fais glisser la séparation à gauche de Documentation pour ajuster sa largeur.");
                    Paragraph("Dans Édition, glisse sur l’image pour tracer ou déplacer. Ctrl + S enregistre la fiche (en mémoire uniquement en démonstration).");
                    Paragraph("Avec Sélection, glisse un objet pour le déplacer et une poignée pour le redimensionner. Les traits et textes les plus récents ont priorité sur les intérieurs transparents. Double-clique sur un texte pour le modifier sur place.");
                    Paragraph("Suppr retire l’objet sélectionné. Ctrl + Z annule et Ctrl + Y rétablit une modification des annotations (30 actions par séance). Dans un champ, ces touches agissent sur la saisie.");
                    break;
                case 2:
                    Paragraph($"Ma Capture · {Journal.Version}\nMode {log.Mode}\nConstruction du {Journal.Built} UTC\nRévision Git des sources\n{Journal.Revision}");
                    Paragraph("Alpha privée · données de test jetables. Ferme Ma Capture avant de relancer l’assistant ou de désinstaller. Le choix du raccourci Bureau est mémorisé. Le lancement est proposé à chaque fin d’installation interactive.");
                    Paragraph("La désinstallation laisse les données locales et les journaux dans ton profil Windows. L’édition installée inclut .NET et WPF. Consulte Notice.txt et le dossier Licences à côté de MaCapture.exe pour les composants et Inno Setup.");
                    break;
                case 3:
                    Paragraph("La sauvegarde manuelle utilise les copies SQLite et la compression ZIP de .NET. Les empreintes des deux bases sont dans le commentaire de l’archive.");
                    Paragraph("Deux bases locales distinctes conservent le catalogue et les images. SQLite est dans le domaine public. Microsoft.Data.Sqlite est sous licence MIT et SQLitePCLRaw sous licence Apache 2.0.");
                    Paragraph("Les composants Windows User32, DWM et GDI repèrent les fenêtres et lisent les pixels visibles. WPF écrit et décode les PNG et JPEG. La copie d’image utilise le presse-papiers Windows. Les commandes de copie ci-dessous concernent uniquement le diagnostic.");
                    Paragraph($"Trucabule · interface et tracés SVG issus de la maquette Ma Capture. Segoe UI et Tahoma sont fournies par Windows sous licence Microsoft. C# et .NET {Environment.Version} avec WPF assurent les fenêtres et le dessin vectoriel. Code source .NET et WPF sous licence MIT, environnement Microsoft installé localement.");
                    var events = log.Read();
                    ButtonLine("Quelque chose n’a pas fonctionné", Report, true);
                    ButtonLine("Ouvrir le dossier des logs", () =>
                    {
                        try { Process.Start(new ProcessStartInfo(log.DirectoryPath) { UseShellExecute = true }); }
                        catch (Exception) { feedback.Text = "Dossier local indisponible."; }
                    });
                    ButtonLine("Copier les détails techniques", () => Copy(events));
                    if (log.Degraded) Paragraph("Journal incomplet · tampon mémoire limité à 256 événements jusqu’à la fermeture.");
                    Paragraph("Journal technique local · UTC · événements les plus récents en premier");
                    var journal = Input("Journal technique", events, "Aucun événement disponible", true);
                    journal.IsReadOnly = true;
                    content.Children.Add(Field(journal, 150));
                    break;
            }
        }
        for (int i = 0; i < 4; i++)
        {
            int index = i;
            tabs.Children.Add(Btn(labels[i], "", () => Select(index), 0, 40));
        }
        var header = Stack(Row(Logo(36), Label("Ma Capture · Aide", 18, "#20355c", Bold).Pad(10)).Pad(0, 0, 0, 12), tabs);
        help.Content = Box(Docked(Dock.Bottom, feedback.Pad(0, 8), Docked(Dock.Top, header.Pad(0, 0, 0, 10), Box(scroll, White, 14, Edge, 14))), "#f7f8fd", padding: 14);
        help.SizeChanged += (_, _) => tabs.Rows = help.ActualWidth < 530 ? 2 : 1;
        help.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape) { if (reporting) CancelReport(); else help.Close(); e.Handled = true; return; }
            if (reporting) return;
            int index = e.Key is >= Key.NumPad1 and <= Key.NumPad4 ? e.Key - Key.NumPad1 : e.Key - Key.D1;
            if (index >= 0 && index < 4) { Select(index); e.Handled = true; }
        };
        help.Closing += (_, _) => { if (reporting) CancelReport(); };
        help.Loaded += (_, _) =>
        {
            Select(0);
            log.Check("aide", "quatre rubriques", tabs.Children.Count + " rubriques", help.IsVisible && tabs.Children.Count == 4, "aide ouverte", start);
        };
        help.ShowDialog();
        owner.Activate();
        if (focus != null) Keyboard.Focus(focus);
    }
}
