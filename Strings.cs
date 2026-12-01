using System.Collections.Generic;

namespace WindowsOptimizer
{
    /// <summary>
    /// Interface texts. Each entry: pt-PT, es-ES, fr-FR, en-GB (same order as AppLanguage).
    /// To add a text: add a key here and use Loc.T("Key") in code or
    /// {Binding [Key], Source={x:Static local:Loc.Instance}} in XAML.
    /// </summary>
    internal static class Strings
    {
        public static string Get(string key, AppLanguage language) =>
            Table.TryGetValue(key, out var v) ? v[(int)language] : key;

        private static string[] L(string pt, string es, string fr, string en) => new[] { pt, es, fr, en };

        private static readonly Dictionary<string, string[]> Table = new()
        {
            // ---- Navigation / page titles ----
            ["Nav_Performance"] = L("Desempenho", "Rendimiento", "Performances", "Performance"),
            ["Nav_Gaming"] = L("FPS e Jogos", "FPS y Juegos", "FPS et Jeux", "FPS & Games"),
            ["Nav_Network"] = L("Rede e Ping", "Red y Ping", "Réseau et Ping", "Network & Ping"),
            ["Nav_Cleanup"] = L("Limpeza e Manutenção", "Limpieza y Mantenimiento", "Nettoyage et Maintenance", "Cleanup & Maintenance"),
            ["Nav_Privacy"] = L("Privacidade", "Privacidad", "Confidentialité", "Privacy"),
            ["Nav_Advanced"] = L("Avançado", "Avanzado", "Avancé", "Advanced"),

            // ---- Page subtitles ----
            ["Sub_Performance"] = L(
                "Ajustes de energia, serviços, efeitos visuais e sistema de ficheiros para um Windows mais rápido.",
                "Ajustes de energía, servicios, efectos visuales y sistema de archivos para un Windows más rápido.",
                "Réglages d'alimentation, de services, d'effets visuels et du système de fichiers pour un Windows plus rapide.",
                "Power, services, visual effects and file system tweaks for a faster Windows."),
            ["Sub_Gaming"] = L(
                "Ajustes para mais FPS, menor input lag e tempos de frame mais estáveis.",
                "Ajustes para más FPS, menor input lag y tiempos de fotograma más estables.",
                "Réglages pour plus de FPS, moins d'input lag et des temps d'image plus stables.",
                "Tweaks for higher FPS, lower input lag and steadier frame times."),
            ["Sub_Network"] = L(
                "Reduz a latência e melhora a estabilidade da ligação em jogos online.",
                "Reduce la latencia y mejora la estabilidad de la conexión en juegos online.",
                "Réduit la latence et améliore la stabilité de la connexion dans les jeux en ligne.",
                "Lowers latency and improves connection stability in online games."),
            ["Sub_Cleanup"] = L(
                "Liberte espaço, limpe a cache e repare o sistema.",
                "Libera espacio, limpia cachés y repara el sistema.",
                "Libérez de l'espace, videz les caches et réparez le système.",
                "Free up space, clear caches and repair the system."),
            ["Sub_Privacy"] = L(
                "Desative a telemetria, os anúncios e a recolha de dados.",
                "Desactiva la telemetría, los anuncios y la recopilación de datos.",
                "Désactivez la télémétrie, les publicités et la collecte de données.",
                "Turn off telemetry, ads and data collection."),
            ["Sub_Advanced"] = L(
                "Ajustes profundos do sistema. Leia com atenção as opções marcadas com RISCO.",
                "Ajustes profundos del sistema. Lee con atención las opciones marcadas como RIESGO.",
                "Réglages système avancés. Lisez attentivement les options marquées RISQUE.",
                "Deep system tweaks. Read options marked RISK carefully."),

            // ---- Sidebar ----
            ["Sidebar_Tagline"] = L("Suite de desempenho do Windows", "Suite de rendimiento de Windows", "Suite de performances Windows", "Windows Performance Suite"),
            ["Sidebar_Categories"] = L("CATEGORIAS", "CATEGORÍAS", "CATÉGORIES", "CATEGORIES"),
            ["Sidebar_Admin"] = L("Modo de administrador ativo", "Modo administrador activo", "Mode administrateur actif", "Administrator mode active"),
            ["Sidebar_Language"] = L("IDIOMA", "IDIOMA", "LANGUE", "LANGUAGE"),
            ["Btn_Website"] = L("Website", "Sitio web", "Site web", "Website"),
            ["Btn_Discord"] = L("Discord", "Discord", "Discord", "Discord"),

            // ---- Item badges / states ----
            ["Badge_Restart"] = L("REINICIAR", "REINICIAR", "REDÉMARRER", "RESTART"),
            ["Badge_Risk"] = L("RISCO", "RIESGO", "RISQUE", "RISK"),
            ["Item_Applying"] = L("A aplicar...", "Aplicando...", "Application...", "Applying..."),
            ["Item_Applied"] = L("Aplicado", "Aplicado", "Appliqué", "Applied"),
            ["Item_Partial"] = L("Parcial", "Parcial", "Partiel", "Partial"),

            // ---- Footer ----
            ["Status_Ready"] = L("Pronto.", "Listo.", "Prêt.", "Ready."),
            ["Status_RestorePoint"] = L("A criar ponto de restauro...", "Creando punto de restauración...", "Création du point de restauration...", "Creating restore point..."),
            ["Status_Applying"] = L("A aplicar: {0}", "Aplicando: {0}", "Application : {0}", "Applying: {0}"),
            ["Status_Finished"] = L("Concluído.", "Finalizado.", "Terminé.", "Finished."),
            ["Footer_RestorePoint"] = L(
                "Criar um ponto de restauro antes de aplicar",
                "Crear un punto de restauración antes de aplicar",
                "Créer un point de restauration avant d'appliquer",
                "Create a restore point before applying"),
            ["Btn_SelectPage"] = L("Selecionar página", "Seleccionar página", "Sélectionner la page", "Select page"),
            ["Btn_ClearSelection"] = L("Limpar seleção", "Borrar selección", "Effacer la sélection", "Clear selection"),
            ["Btn_Apply"] = L("APLICAR OTIMIZAÇÕES", "APLICAR OPTIMIZACIONES", "APPLIQUER LES OPTIMISATIONS", "APPLY OPTIMISATIONS"),
            ["Selected_One"] = L("1 selecionada", "1 seleccionada", "1 sélectionnée", "1 selected"),
            ["Selected_Many"] = L("{0} selecionadas", "{0} seleccionadas", "{0} sélectionnées", "{0} selected"),

            // ---- Log ----
            ["Log_Ready"] = L(
                "FC Optimizer pronto. Selecione as otimizações e clique em Aplicar.",
                "FC Optimizer listo. Selecciona las optimizaciones y pulsa Aplicar.",
                "FC Optimizer est prêt. Sélectionnez des optimisations et cliquez sur Appliquer.",
                "FC Optimizer ready. Select optimisations and click Apply."),
            ["Log_CreatingRP"] = L(
                "A criar ponto de restauro do sistema...",
                "Creando punto de restauración del sistema...",
                "Création d'un point de restauration système...",
                "Creating system restore point..."),
            ["Log_RPOk"] = L("Ponto de restauro criado.", "Punto de restauración creado.", "Point de restauration créé.", "Restore point created."),
            ["Log_RPFail"] = L(
                "Não foi possível criar um ponto de restauro (o Windows só permite um a cada 24 h). A continuar...",
                "No se pudo crear un punto de restauración (Windows solo permite uno cada 24 h). Continuando...",
                "Impossible de créer un point de restauration (Windows n'en autorise qu'un toutes les 24 h). Poursuite...",
                "Could not create a restore point (Windows only allows one every 24h). Continuing..."),
            ["Log_Done"] = L("Concluído", "Hecho", "Terminé", "Done"),
            ["Log_Partial"] = L(
                "Aplicado parcialmente (alguns componentes podem não existir nesta versão do Windows)",
                "Aplicado parcialmente (puede que algunos componentes no existan en esta versión de Windows)",
                "Appliqué partiellement (certains composants peuvent ne pas exister sur cette version de Windows)",
                "Partially applied (some components may not exist on this Windows version)"),
            ["Log_Finished"] = L(
                "Concluído: {0} aplicadas, {1} parciais.",
                "Finalizado: {0} aplicadas, {1} parciales.",
                "Terminé : {0} appliquées, {1} partielles.",
                "Finished: {0} applied, {1} partial."),
            ["Log_Restarting"] = L("A reiniciar o computador...", "Reiniciando el ordenador...", "Redémarrage de l'ordinateur...", "Restarting the computer..."),
            ["Log_RestartFail"] = L("Não foi possível reiniciar: {0}", "No se pudo reiniciar: {0}", "Impossible de redémarrer : {0}", "Could not restart: {0}"),

            // ---- Dialogs ----
            ["Dlg_Ok"] = L("OK", "Aceptar", "OK", "OK"),
            ["Dlg_NothingTitle"] = L("Nada selecionado", "Nada seleccionado", "Aucune sélection", "Nothing selected"),
            ["Dlg_NothingMsg"] = L(
                "Selecione pelo menos uma otimização antes de aplicar.",
                "Selecciona al menos una optimización antes de aplicar.",
                "Sélectionnez au moins une optimisation avant d'appliquer.",
                "Select at least one optimisation before applying."),
            ["Dlg_WarningTitle"] = L("Aviso", "Advertencia", "Avertissement", "Warning"),
            ["Dlg_WarningMsg"] = L(
                "Selecionou otimizações marcadas com RISCO, que reduzem as proteções do Windows. Tem a certeza de que quer continuar?",
                "Has seleccionado optimizaciones marcadas como RIESGO, que reducen las protecciones de Windows. ¿Seguro que quieres continuar?",
                "Vous avez sélectionné des optimisations marquées RISQUE, qui réduisent les protections de Windows. Voulez-vous vraiment continuer ?",
                "You selected optimisations marked RISK, which reduce Windows protections. Do you really want to continue?"),
            ["Dlg_Continue"] = L("Continuar", "Continuar", "Continuer", "Continue"),
            ["Dlg_Cancel"] = L("Cancelar", "Cancelar", "Annuler", "Cancel"),
            ["Dlg_RestartTitle"] = L("Reinício recomendado", "Se recomienda reiniciar", "Redémarrage recommandé", "Restart recommended"),
            ["Dlg_RestartMsg"] = L(
                "Algumas otimizações só têm efeito total depois de reiniciar o computador. Guarde primeiro o seu trabalho. Reiniciar agora?",
                "Algunas optimizaciones solo surten pleno efecto después de reiniciar el ordenador. Guarda antes tu trabajo. ¿Reiniciar ahora?",
                "Certaines optimisations ne prennent pleinement effet qu'après le redémarrage de l'ordinateur. Enregistrez d'abord votre travail. Redémarrer maintenant ?",
                "Some optimisations only take full effect after restarting your computer. Save your work first. Restart now?"),
            ["Dlg_RestartNow"] = L("Reiniciar agora", "Reiniciar ahora", "Redémarrer maintenant", "Restart now"),
            ["Dlg_Later"] = L("Mais tarde", "Más tarde", "Plus tard", "Later"),
            ["Dlg_DoneTitle"] = L("Concluído", "Hecho", "Terminé", "Done"),
            ["Dlg_DoneMsg"] = L(
                "As otimizações selecionadas foram aplicadas.",
                "Se aplicaron las optimizaciones seleccionadas.",
                "Les optimisations sélectionnées ont été appliquées.",
                "The selected optimisations were applied."),

            // ---- App start-up ----
            ["App_AdminNeeded"] = L(
                "O FC Optimizer precisa de permissões de administrador para aplicar otimizações.\n\nAbra-o novamente e aceite o pedido do Windows (UAC).",
                "FC Optimizer necesita permisos de administrador para aplicar optimizaciones.\n\nÁbrelo de nuevo y acepta el aviso de Windows (UAC).",
                "FC Optimizer a besoin des droits administrateur pour appliquer les optimisations.\n\nRouvrez-le et acceptez l'invite Windows (UAC).",
                "FC Optimizer needs administrator permissions to apply optimisations.\n\nOpen it again and accept the Windows (UAC) prompt."),
        };
    }
}
