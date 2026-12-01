using System.Collections.Generic;

namespace WindowsOptimizer
{
    /// <summary>
    /// Translations of the optimizations in OptimizationCatalog.cs.
    /// The key is the English (UK) name used in the catalog. English text comes from the catalog itself.
    /// Each entry: pt-PT name, pt-PT description, es-ES name, es-ES description, fr-FR name, fr-FR description.
    /// If an item has no entry here, its English text is shown.
    /// </summary>
    internal static class ItemTranslations
    {
        public static string GetName(string key, AppLanguage language)
        {
            if (language == AppLanguage.English || !Table.TryGetValue(key, out var v)) return key;
            return v[(int)language * 2];
        }

        public static string GetDescription(string key, string english, AppLanguage language)
        {
            if (language == AppLanguage.English || !Table.TryGetValue(key, out var v)) return english;
            return v[(int)language * 2 + 1];
        }

        private static string[] T(string ptName, string ptDesc, string esName, string esDesc, string frName, string frDesc) =>
            new[] { ptName, ptDesc, esName, esDesc, frName, frDesc };

        private static readonly Dictionary<string, string[]> Table = new()
        {
            // ============================ PERFORMANCE ============================
            ["Power plan: Maximum Performance"] = T(
                "Plano de energia: Desempenho máximo",
                "Ativa o plano Desempenho Máximo e desativa a limitação do CPU, o core parking, a suspensão seletiva de USB e a poupança de energia PCIe.",
                "Plan de energía: Máximo rendimiento",
                "Activa el plan de Máximo rendimiento y desactiva la limitación de la CPU, el core parking, la suspensión selectiva de USB y el ahorro de energía de PCIe.",
                "Mode d'alimentation : Performances maximales",
                "Active le mode Performances optimales et désactive la limitation du processeur, le core parking, la suspension sélective USB et les économies d'énergie PCIe."),

            ["Disable Power Throttling"] = T(
                "Desativar o Power Throttling",
                "Impede o Windows de reduzir o desempenho das aplicações em segundo plano para poupar energia.",
                "Desactivar Power Throttling",
                "Evita que Windows reduzca el rendimiento de las aplicaciones en segundo plano para ahorrar energía.",
                "Désactiver le Power Throttling",
                "Empêche Windows de réduire les performances des applications en arrière-plan pour économiser l'énergie."),

            ["Disable hibernation"] = T(
                "Desativar a hibernação",
                "Liberta vários GB de espaço em disco (hiberfil.sys). O Arranque Rápido deixa de estar disponível.",
                "Desactivar la hibernación",
                "Libera varios GB de espacio en disco (hiberfil.sys). El inicio rápido dejará de estar disponible.",
                "Désactiver l'hibernation",
                "Libère plusieurs Go d'espace disque (hiberfil.sys). Le démarrage rapide ne sera plus disponible."),

            ["Disable indexing (Windows Search)"] = T(
                "Desativar a indexação (Windows Search)",
                "Para o serviço que indexa ficheiros em segundo plano, reduzindo a utilização do disco e do CPU. As pesquisas no Explorador de Ficheiros ficam mais lentas.",
                "Desactivar la indexación (Windows Search)",
                "Detiene el servicio que indexa archivos en segundo plano y reduce el uso de disco y CPU. Las búsquedas en el Explorador de archivos serán más lentas.",
                "Désactiver l'indexation (Windows Search)",
                "Arrête le service qui indexe les fichiers en arrière-plan, ce qui réduit l'utilisation du disque et du processeur. Les recherches dans l'Explorateur de fichiers deviennent plus lentes."),

            ["Disable SysMain (Superfetch)"] = T(
                "Desativar o SysMain (Superfetch)",
                "Recomendado em SSD. Em discos rígidos mecânicos pode atrasar o arranque das aplicações.",
                "Desactivar SysMain (Superfetch)",
                "Recomendado en SSD. En discos duros mecánicos puede ralentizar la apertura de aplicaciones.",
                "Désactiver SysMain (Superfetch)",
                "Recommandé sur les SSD. Sur les disques durs mécaniques, il peut ralentir le lancement des applications."),

            ["Reduce visual effects and animations"] = T(
                "Reduzir efeitos visuais e animações",
                "Desativa a transparência e as animações das janelas, da barra de tarefas e dos menus para uma interface mais ágil.",
                "Reducir efectos visuales y animaciones",
                "Desactiva la transparencia y las animaciones de ventanas, barra de tareas y menús para una interfaz más ágil.",
                "Réduire les effets visuels et les animations",
                "Désactive la transparence et les animations des fenêtres, de la barre des tâches et des menus pour une interface plus réactive."),

            ["Remove startup app delay"] = T(
                "Remover o atraso das aplicações de arranque",
                "Remove o atraso artificial que o Windows aplica às aplicações de arranque depois de iniciar sessão.",
                "Quitar el retraso de las aplicaciones de inicio",
                "Elimina el retraso artificial que Windows aplica a las aplicaciones de inicio tras iniciar sesión.",
                "Supprimer le délai des applications au démarrage",
                "Supprime le délai artificiel que Windows applique aux applications de démarrage après l'ouverture de session."),

            ["Disable background apps"] = T(
                "Desativar aplicações em segundo plano",
                "Impede que as aplicações da Microsoft Store sejam executadas em segundo plano e consumam CPU e RAM.",
                "Desactivar aplicaciones en segundo plano",
                "Impide que las aplicaciones de Microsoft Store se ejecuten en segundo plano y consuman CPU y RAM.",
                "Désactiver les applications en arrière-plan",
                "Empêche les applications du Microsoft Store de s'exécuter en arrière-plan et d'utiliser le processeur et la RAM."),

            ["Foreground app CPU priority"] = T(
                "Prioridade de CPU da aplicação em primeiro plano",
                "Dá prioridade de agendamento ao programa ou jogo que está a utilizar.",
                "Prioridad de CPU de la aplicación en primer plano",
                "Da prioridad de planificación al programa o juego que estás usando.",
                "Priorité processeur de l'application au premier plan",
                "Donne la priorité d'ordonnancement au programme ou au jeu que vous utilisez."),

            ["Optimise NTFS file system"] = T(
                "Otimizar o sistema de ficheiros NTFS",
                "Deixa de atualizar as datas de último acesso e de criar nomes curtos 8.3, e permite que o NTFS use mais memória para estruturas internas. Menos escritas no disco.",
                "Optimizar el sistema de archivos NTFS",
                "Deja de actualizar las marcas de último acceso y de crear nombres cortos 8.3, y permite que NTFS use más memoria para estructuras internas. Menos escrituras en disco.",
                "Optimiser le système de fichiers NTFS",
                "Cesse de mettre à jour les horodatages de dernier accès et de créer des noms courts 8.3, et permet à NTFS d'utiliser plus de mémoire pour ses structures internes. Moins d'écritures sur le disque."),

            // ============================ FPS & GAMES ============================
            ["Enable Game Mode"] = T(
                "Ativar o Modo de Jogo",
                "O Windows dá prioridade ao jogo em primeiro plano e evita que tarefas em segundo plano, como atualizações, o interrompam.",
                "Activar el Modo juego",
                "Windows da prioridad al juego en primer plano e impide que tareas en segundo plano, como las actualizaciones, lo interrumpan.",
                "Activer le Mode Jeu",
                "Windows donne la priorité au jeu au premier plan et empêche les tâches en arrière-plan, comme les mises à jour, de l'interrompre."),

            ["Disable background recording (Game DVR)"] = T(
                "Desativar a gravação em segundo plano (Game DVR)",
                "Remove a gravação automática de clipes, que consome GPU, CPU e disco enquanto joga.",
                "Desactivar la grabación en segundo plano (Game DVR)",
                "Elimina la grabación automática de clips, que consume GPU, CPU y disco mientras juegas.",
                "Désactiver l'enregistrement en arrière-plan (Game DVR)",
                "Supprime l'enregistrement automatique de clips, qui utilise le GPU, le processeur et le disque pendant que vous jouez."),

            ["Disable Xbox Game Bar"] = T(
                "Desativar a Xbox Game Bar",
                "Desliga a sobreposição da Game Bar e os respetivos atalhos, libertando recursos e evitando janelas instantâneas durante os jogos.",
                "Desactivar Xbox Game Bar",
                "Apaga la superposición de la Game Bar y sus atajos, liberando recursos y evitando ventanas emergentes durante las partidas.",
                "Désactiver la Xbox Game Bar",
                "Désactive la superposition de la Game Bar et ses raccourcis, libérant des ressources et évitant les fenêtres contextuelles pendant les jeux."),

            ["Disable fullscreen optimisations"] = T(
                "Desativar otimizações de ecrã inteiro",
                "Executa os jogos em ecrã inteiro exclusivo verdadeiro, para menor input lag e tempos de frame mais estáveis.",
                "Desactivar optimizaciones de pantalla completa",
                "Ejecuta los juegos en pantalla completa exclusiva real para reducir el input lag y estabilizar los tiempos de fotograma.",
                "Désactiver les optimisations plein écran",
                "Exécute les jeux en véritable plein écran exclusif pour un input lag réduit et des temps d'image plus stables."),

            ["Windowed game optimisations"] = T(
                "Otimizações para jogos em janela",
                "Ativa o modelo de apresentação mais eficiente do DirectX para jogos em janela e sem limites.",
                "Optimizaciones para juegos en ventana",
                "Activa el modelo de presentación más eficiente de DirectX para juegos en ventana y sin bordes.",
                "Optimisations des jeux en fenêtré",
                "Active le modèle de présentation le plus efficace de DirectX pour les jeux en fenêtré et en fenêtré sans bordure."),

            ["Hardware-accelerated GPU scheduling"] = T(
                "Agendamento de GPU acelerado por hardware",
                "A GPU gere a sua própria memória de vídeo, reduzindo a carga do CPU e a latência. Requer uma GPU e controladores compatíveis.",
                "Programación de GPU acelerada por hardware",
                "La GPU gestiona su propia memoria de vídeo, lo que reduce la carga de la CPU y la latencia. Requiere una GPU y controladores compatibles.",
                "Planification GPU accélérée par le matériel",
                "Le GPU gère sa propre mémoire vidéo, ce qui réduit la charge du processeur et la latence. Nécessite un GPU et des pilotes compatibles."),

            ["Maximum priority for games (multimedia)"] = T(
                "Prioridade máxima para jogos (multimédia)",
                "Remove os limites de recursos do primeiro plano e aumenta a prioridade de CPU e GPU das tarefas de jogos.",
                "Prioridad máxima para juegos (multimedia)",
                "Elimina los límites de recursos del primer plano y aumenta la prioridad de CPU y GPU de las tareas de juego.",
                "Priorité maximale pour les jeux (multimédia)",
                "Supprime les limites de ressources du premier plan et augmente la priorité processeur et GPU des tâches de jeu."),

            ["Optimise system timer (lower latency)"] = T(
                "Otimizar o temporizador do sistema (menor latência)",
                "Desativa o Dynamic Tick e usa o relógio da plataforma, o que pode reduzir a latência de entrada e os micro-engasgos em alguns sistemas.",
                "Optimizar el temporizador del sistema (menor latencia)",
                "Desactiva Dynamic Tick y usa el reloj de la plataforma, lo que puede reducir la latencia de entrada y los microtirones en algunos sistemas.",
                "Optimiser la minuterie système (latence réduite)",
                "Désactive le Dynamic Tick et utilise l'horloge de la plateforme, ce qui peut réduire la latence d'entrée et les micro-saccades sur certains systèmes."),

            ["Global timer resolution"] = T(
                "Resolução global do temporizador",
                "Permite que cada aplicação peça a sua própria resolução de temporizador (Windows 11), melhorando o ritmo de frames.",
                "Resolución global del temporizador",
                "Permite que cada aplicación solicite su propia resolución de temporizador (Windows 11) y mejora la fluidez de los fotogramas.",
                "Résolution globale de la minuterie",
                "Permet à chaque application de demander sa propre résolution de minuterie (Windows 11), ce qui améliore la fluidité des images."),

            ["Disable mouse acceleration"] = T(
                "Desativar a aceleração do rato",
                "Movimento do rato 1:1 sem aceleração, ideal para jogos de tiros. Aplica-se depois de terminar sessão e voltar a iniciá-la.",
                "Desactivar la aceleración del ratón",
                "Movimiento del ratón 1:1 sin aceleración, ideal para shooters. Se aplica después de cerrar sesión y volver a iniciarla.",
                "Désactiver l'accélération de la souris",
                "Mouvement de la souris 1:1 sans accélération, idéal pour les jeux de tir. S'applique après la fermeture puis la réouverture de session."),

            // ============================ NETWORK ============================
            ["Optimise TCP/IP"] = T(
                "Otimizar TCP/IP",
                "Ajusta o auto-tuning, o controlo de congestionamento e o RSS, e desativa os timestamps e o ECN para ligações mais reativas.",
                "Optimizar TCP/IP",
                "Ajusta el auto-tuning, el control de congestión y RSS, y desactiva las marcas de tiempo y ECN para conexiones más rápidas.",
                "Optimiser TCP/IP",
                "Règle l'auto-tuning, le contrôle de congestion et le RSS, et désactive les horodatages et l'ECN pour des connexions plus réactives."),

            ["Lower ping: disable Nagle's algorithm"] = T(
                "Reduzir o ping: desativar o algoritmo de Nagle",
                "Envia os pacotes imediatamente em vez de os agrupar, reduzindo a latência em jogos online.",
                "Reducir el ping: desactivar el algoritmo de Nagle",
                "Envía los paquetes de inmediato en lugar de agruparlos, lo que reduce la latencia en juegos online.",
                "Réduire le ping : désactiver l'algorithme de Nagle",
                "Envoie les paquets immédiatement au lieu de les regrouper, ce qui réduit la latence dans les jeux en ligne."),

            ["Unlock reserved bandwidth (QoS)"] = T(
                "Desbloquear largura de banda reservada (QoS)",
                "Remove o limite de largura de banda que o Windows reserva para o tráfego QoS.",
                "Desbloquear el ancho de banda reservado (QoS)",
                "Elimina el límite de ancho de banda que Windows reserva para el tráfico QoS.",
                "Débloquer la bande passante réservée (QoS)",
                "Supprime la limite de bande passante que Windows réserve au trafic QoS."),

            ["Fast DNS (Cloudflare 1.1.1.1)"] = T(
                "DNS rápido (Cloudflare 1.1.1.1)",
                "Define 1.1.1.1 / 1.0.0.1 como DNS nas ligações ativas para uma resolução de nomes mais rápida e privada.",
                "DNS rápido (Cloudflare 1.1.1.1)",
                "Establece 1.1.1.1 / 1.0.0.1 como DNS en las conexiones activas para una resolución de nombres más rápida y privada.",
                "DNS rapide (Cloudflare 1.1.1.1)",
                "Définit 1.1.1.1 / 1.0.0.1 comme DNS sur les connexions actives pour une résolution de noms plus rapide et plus privée."),

            ["Flush DNS and renew IP"] = T(
                "Limpar DNS e renovar IP",
                "Limpa a cache DNS e renova o endereço IP. A ligação cai durante alguns segundos.",
                "Vaciar DNS y renovar IP",
                "Borra la caché DNS y renueva tu dirección IP. La conexión se cae durante unos segundos.",
                "Vider le DNS et renouveler l'IP",
                "Vide le cache DNS et renouvelle votre adresse IP. La connexion est coupée quelques secondes."),

            ["Reset Winsock and IP stack"] = T(
                "Repor Winsock e pilha IP",
                "Corrige problemas de ligação, lag e DNS repondo a pilha de rede nos valores predefinidos.",
                "Restablecer Winsock y la pila IP",
                "Soluciona problemas de conexión, lag y DNS restableciendo la pila de red a sus valores predeterminados.",
                "Réinitialiser Winsock et la pile IP",
                "Corrige les problèmes de connexion, de lag et de DNS en rétablissant la pile réseau aux valeurs par défaut."),

            // ============================ CLEANUP & MAINTENANCE ============================
            ["Clear temporary files"] = T(
                "Limpar ficheiros temporários",
                "Elimina o conteúdo das pastas temporárias do utilizador e do Windows.",
                "Borrar archivos temporales",
                "Elimina el contenido de las carpetas temporales del usuario y de Windows.",
                "Supprimer les fichiers temporaires",
                "Supprime le contenu des dossiers temporaires de l'utilisateur et de Windows."),

            ["Clear Prefetch"] = T(
                "Limpar Prefetch",
                "Elimina ficheiros prefetch antigos do Windows.",
                "Borrar Prefetch",
                "Elimina los archivos prefetch antiguos de Windows.",
                "Vider Prefetch",
                "Supprime les anciens fichiers prefetch de Windows."),

            ["Clear Windows Update cache"] = T(
                "Limpar a cache do Windows Update",
                "Para o serviço, elimina as atualizações transferidas e volta a iniciá-lo.",
                "Borrar la caché de Windows Update",
                "Detiene el servicio, elimina las actualizaciones descargadas y lo vuelve a iniciar.",
                "Vider le cache de Windows Update",
                "Arrête le service, supprime les mises à jour téléchargées et le redémarre."),

            ["Clear shader caches (DirectX / NVIDIA)"] = T(
                "Limpar caches de shaders (DirectX / NVIDIA)",
                "Elimina as caches de shaders. Corrige engasgos causados por caches corrompidas; os jogos recriam-nas no primeiro arranque.",
                "Borrar cachés de shaders (DirectX / NVIDIA)",
                "Elimina las cachés de shaders. Corrige tirones causados por cachés dañadas; los juegos las recrean en el primer inicio.",
                "Vider les caches de shaders (DirectX / NVIDIA)",
                "Supprime les caches de shaders. Corrige les saccades causées par des caches corrompus ; les jeux les recréent au premier lancement."),

            ["Empty Recycle Bin"] = T(
                "Esvaziar a Reciclagem",
                "Elimina permanentemente tudo o que está na Reciclagem.",
                "Vaciar la papelera de reciclaje",
                "Elimina de forma permanente todo lo que hay en la papelera de reciclaje.",
                "Vider la Corbeille",
                "Supprime définitivement tout le contenu de la Corbeille."),

            ["Clear error reports and Delivery Optimisation"] = T(
                "Limpar relatórios de erros e Otimização de Entrega",
                "Remove relatórios de erros antigos e a cache de partilha de atualizações.",
                "Borrar informes de errores y Optimización de distribución",
                "Elimina los informes de errores antiguos y la caché de uso compartido de actualizaciones.",
                "Supprimer les rapports d'erreurs et l'Optimisation de la distribution",
                "Supprime les anciens rapports d'erreurs et le cache de partage des mises à jour."),

            ["Optimise drive C:"] = T(
                "Otimizar a unidade C:",
                "Executa o otimizador do Windows (TRIM em SSD, desfragmentação em HDD).",
                "Optimizar la unidad C:",
                "Ejecuta el optimizador de Windows (TRIM en SSD, desfragmentación en HDD).",
                "Optimiser le lecteur C:",
                "Exécute l'optimiseur de Windows (TRIM sur les SSD, défragmentation sur les disques durs)."),

            ["Enable Compact OS"] = T(
                "Ativar o Compact OS",
                "Comprime os ficheiros do sistema para poupar espaço em disco.",
                "Activar Compact OS",
                "Comprime los archivos del sistema para ahorrar espacio en disco.",
                "Activer Compact OS",
                "Compresse les fichiers système pour économiser de l'espace disque."),

            ["Clean up old Windows components (DISM)"] = T(
                "Limpar componentes antigos do Windows (DISM)",
                "Remove versões de componentes substituídas e liberta espaço. Pode demorar alguns minutos.",
                "Limpiar componentes antiguos de Windows (DISM)",
                "Elimina versiones de componentes reemplazadas y libera espacio. Puede tardar unos minutos.",
                "Nettoyer les anciens composants Windows (DISM)",
                "Supprime les versions de composants remplacées et libère de l'espace. Peut prendre quelques minutes."),

            ["Repair system image (DISM RestoreHealth)"] = T(
                "Reparar a imagem do sistema (DISM RestoreHealth)",
                "Analisa e repara o arquivo de componentes do Windows. Pode demorar bastante tempo.",
                "Reparar la imagen del sistema (DISM RestoreHealth)",
                "Analiza y repara el almacén de componentes de Windows. Puede tardar mucho tiempo.",
                "Réparer l'image système (DISM RestoreHealth)",
                "Analyse et répare le magasin de composants Windows. Peut prendre beaucoup de temps."),

            ["Verify system files (SFC)"] = T(
                "Verificar ficheiros do sistema (SFC)",
                "Analisa e repara ficheiros protegidos do Windows que estejam corrompidos. Pode demorar bastante tempo.",
                "Comprobar archivos del sistema (SFC)",
                "Analiza y repara los archivos protegidos de Windows dañados. Puede tardar mucho tiempo.",
                "Vérifier les fichiers système (SFC)",
                "Analyse et répare les fichiers protégés de Windows corrompus. Peut prendre beaucoup de temps."),

            ["Update all apps (WinGet)"] = T(
                "Atualizar todas as aplicações (WinGet)",
                "Atualiza todos os programas instalados através do Gestor de Pacotes do Windows.",
                "Actualizar todas las aplicaciones (WinGet)",
                "Actualiza todos los programas instalados mediante el Administrador de paquetes de Windows.",
                "Mettre à jour toutes les applications (WinGet)",
                "Met à jour tous les programmes installés via le Gestionnaire de package Windows."),

            // ============================ PRIVACY ============================
            ["Disable telemetry services"] = T(
                "Desativar serviços de telemetria",
                "Para e desativa o DiagTrack e o dmwappushservice, que recolhem e enviam dados de utilização.",
                "Desactivar servicios de telemetría",
                "Detiene y desactiva DiagTrack y dmwappushservice, que recopilan y envían datos de uso.",
                "Désactiver les services de télémétrie",
                "Arrête et désactive DiagTrack et dmwappushservice, qui collectent et envoient des données d'utilisation."),

            ["Minimum telemetry"] = T(
                "Telemetria mínima",
                "Define o nível de dados de diagnóstico do Windows para o mais baixo permitido.",
                "Telemetría mínima",
                "Establece el nivel de datos de diagnóstico de Windows en el más bajo permitido.",
                "Télémétrie minimale",
                "Définit le niveau de données de diagnostic de Windows sur le plus bas autorisé."),

            ["Disable advertising ID"] = T(
                "Desativar o ID de publicidade",
                "Impede que as aplicações usem um identificador para mostrar anúncios personalizados.",
                "Desactivar el ID de publicidad",
                "Impide que las aplicaciones usen un identificador para mostrar anuncios personalizados.",
                "Désactiver l'identifiant publicitaire",
                "Empêche les applications d'utiliser un identifiant pour afficher des publicités personnalisées."),

            ["Disable Windows suggestions and ads"] = T(
                "Desativar sugestões e anúncios do Windows",
                "Remove as sugestões do menu Iniciar, as notificações promocionais e a instalação silenciosa de aplicações patrocinadas.",
                "Desactivar sugerencias y anuncios de Windows",
                "Elimina las sugerencias del menú Inicio, las notificaciones promocionales y la instalación silenciosa de aplicaciones patrocinadas.",
                "Désactiver les suggestions et publicités Windows",
                "Supprime les suggestions du menu Démarrer, les notifications promotionnelles et l'installation silencieuse d'applications sponsorisées."),

            ["Disable activity history"] = T(
                "Desativar o histórico de atividades",
                "Impede o Windows de guardar e sincronizar o seu histórico de atividades.",
                "Desactivar el historial de actividades",
                "Impide que Windows almacene y sincronice tu historial de actividades.",
                "Désactiver l'historique des activités",
                "Empêche Windows de stocker et de synchroniser votre historique d'activités."),

            ["Disable Windows error reporting"] = T(
                "Desativar o relatório de erros do Windows",
                "Para o serviço de relatório de erros e impede o envio de dados de falhas para a Microsoft.",
                "Desactivar el informe de errores de Windows",
                "Detiene el servicio de informe de errores e impide que se envíen datos de fallos a Microsoft.",
                "Désactiver le rapport d'erreurs Windows",
                "Arrête le service de rapport d'erreurs et empêche l'envoi des données de plantage à Microsoft."),

            // ============================ ADVANCED ============================
            ["Optimise memory management"] = T(
                "Otimizar a gestão de memória",
                "Mantém o ficheiro de paginação ao encerrar, impede a paginação do kernel, ativa a cache de sistema grande e desliga o Prefetcher/Superfetch. Recomendado com 16 GB de RAM ou mais.",
                "Optimizar la gestión de memoria",
                "Conserva el archivo de paginación al apagar, evita la paginación del kernel, activa la caché de sistema grande y desactiva Prefetcher/Superfetch. Recomendado con 16 GB de RAM o más.",
                "Optimiser la gestion de la mémoire",
                "Conserve le fichier d'échange à l'arrêt, empêche la pagination du noyau, active le grand cache système et désactive Prefetcher/Superfetch. Recommandé avec 16 Go de RAM ou plus."),

            ["Check disk C: on next boot"] = T(
                "Verificar o disco C: no próximo arranque",
                "Agenda uma análise completa de erros e setores danificados. Pode demorar bastante tempo durante o arranque.",
                "Comprobar el disco C: en el próximo inicio",
                "Programa un análisis completo de errores y sectores defectuosos. Puede tardar mucho durante el inicio.",
                "Vérifier le disque C: au prochain démarrage",
                "Planifie une analyse complète des erreurs et des secteurs défectueux. Cela peut prendre beaucoup de temps au démarrage."),

            ["Disable DEP / NX"] = T(
                "Desativar DEP / NX",
                "Desliga a Prevenção de Execução de Dados. Enfraquece a proteção contra malware e quase não traz ganhos reais. Apenas para utilizadores que sabem o que estão a fazer.",
                "Desactivar DEP / NX",
                "Desactiva la Prevención de ejecución de datos. Debilita la protección contra malware y casi no aporta ganancias reales. Solo para usuarios que saben lo que hacen.",
                "Désactiver DEP / NX",
                "Désactive la Prévention de l'exécution des données. Affaiblit la protection contre les logiciels malveillants et n'apporte presque aucun gain réel. Réservé aux utilisateurs avertis."),

            ["Disable NTFS encryption (EFS)"] = T(
                "Desativar a encriptação NTFS (EFS)",
                "Impede a utilização do Sistema de Ficheiros com Encriptação neste computador. Os ficheiros que já estejam encriptados podem deixar de abrir.",
                "Desactivar el cifrado NTFS (EFS)",
                "Impide el uso del Sistema de archivos de cifrado en este ordenador. Los archivos ya cifrados pueden dejar de abrirse.",
                "Désactiver le chiffrement NTFS (EFS)",
                "Empêche l'utilisation du système de fichiers EFS sur cet ordinateur. Les fichiers déjà chiffrés peuvent ne plus s'ouvrir."),
        };
    }
}
