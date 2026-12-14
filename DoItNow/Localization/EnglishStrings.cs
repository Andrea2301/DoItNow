using System;
using System.Collections.Generic;

namespace DoItNow.Localization
{
    /// <summary>
    /// Traducciones al inglés. La clave es el texto original en español, así que
    /// una cadena sin traducir simplemente se muestra en español en vez de una
    /// clave técnica. Añadir un idioma nuevo es crear otro diccionario.
    /// </summary>
    internal static class EnglishStrings
    {
        public static readonly IReadOnlyDictionary<string, string> Map =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                // ── Navegación y ventana principal ──────────────────────────
                ["Agenda del día"] = "Today's agenda",
                ["Sin tareas para este día"] = "No tasks for this day",
                ["Aprovecha el espacio para planificar o disfrutar el descanso."] =
                    "Use the space to plan ahead or enjoy the break.",
                ["Filtros rápidos"] = "Quick filters",
                ["💼 Trabajo"] = "💼 Work",
                ["💪 Salud"] = "💪 Health",
                ["📚 Estudio"] = "📚 Study",
                ["✨ Todas"] = "✨ All",
                ["PENDIENTES"] = "PENDING",
                [" tareas"] = " tasks",
                ["COMPLETADAS HOY"] = "COMPLETED TODAY",
                [" hechas"] = " done",
                ["PROGRESO"] = "PROGRESS",
                ["Buscar tareas..."] = "Search tasks...",
                ["Hoy"] = "Today",
                ["NUEVA ACTIVIDAD / TAREA"] = "NEW ACTIVITY / TASK",
                ["PRIORIDAD / COLOR"] = "PRIORITY / COLOR",
                ["CATEGORÍA"] = "CATEGORY",
                ["SEMANA"] = "WEEK",
                ["PLAN DEL DÍA"] = "DAY PLAN",
                ["✓ Hecho"] = "✓ Done",
                ["Día despejado"] = "Clear day",
                ["No hay tareas programadas para este día."] = "No tasks scheduled for this day.",
                ["PRÓXIMAS"] = "UPCOMING",
                ["Sin pendientes próximos"] = "No upcoming tasks",
                ["Tu agenda está al día."] = "Your agenda is up to date.",
                ["Mis Tareas"] = "My Tasks",
                ["Busca, filtra y organiza tus actividades."] =
                    "Search, filter and organize your activities.",
                ["Guardar"] = "Save",
                ["No hay tareas con estos filtros"] = "No tasks match these filters",
                ["Prueba otra categoría o crea una nueva tarea."] =
                    "Try another category or create a new task.",
                ["Chat"] = "Chat",
                ["Documentos"] = "Documents",
                ["Preparando tu espacio…"] = "Preparing your workspace…",
                ["+ Nueva"] = "+ New",
                ["+ Nueva tarea"] = "+ New task",
                ["➕ Guardar"] = "➕ Save",
                ["💾 Guardar"] = "💾 Save",
                ["+ Nueva Tarea"] = "+ New Task",
                ["DoItNow - TimeFrame"] = "DoItNow - TimeFrame",

                // ── Tooltips de la ventana principal ────────────────────────
                ["Minimizar"] = "Minimize",
                ["Maximizar / Restaurar"] = "Maximize / Restore",
                ["Cerrar"] = "Close",
                ["Dashboard"] = "Dashboard",
                ["Notas de código"] = "Code notes",
                ["Bóveda de claves"] = "Key vault",
                ["Asistente IA"] = "AI assistant",
                ["Configuración"] = "Settings",
                ["Cerrar sesión"] = "Sign out",
                ["Ocultar formulario"] = "Hide form",
                ["Cancelar"] = "Cancel",
                ["Editar"] = "Edit",
                ["Eliminar"] = "Delete",
                ["Buscar tareas por título o descripción..."] =
                    "Search tasks by title or description...",
                ["Filtrar tareas por categoría"] = "Filter tasks by category",
                ["Marcar como completada"] = "Mark as completed",
                ["Editar tarea"] = "Edit task",
                ["Eliminar tarea"] = "Delete task",

                // ── Tablero de tareas ───────────────────────────────────────
                ["Tablero"] = "Board",
                ["Tarjetas"] = "Cards",
                ["Vista de tablero"] = "Board view",
                ["Vista de tarjetas"] = "Card view",
                ["Pendientes"] = "Pending",
                ["En curso"] = "In progress",
                ["Completadas"] = "Completed",
                ["Añadir tarea"] = "Add task",
                ["Añadir tarea en esta columna"] = "Add task in this column",
                ["Sin tareas"] = "No tasks",
                ["Vencida"] = "Overdue",
                ["Iniciar"] = "Start",
                ["Pausar"] = "Pause",
                ["Iniciar tarea"] = "Start task",
                ["Pausar tarea"] = "Pause task",

                // ── Chat / Asistente ────────────────────────────────────────
                ["Asistente de Productividad DoItNow"] = "DoItNow Productivity Assistant",
                ["Reconectar"] = "Reconnect",
                ["Limpiar"] = "Clear",
                ["Sugerencias rápidas:"] = "Quick suggestions:",
                ["🗓️ Planificar hoy"] = "🗓️ Plan today",
                ["⚡ Priorizar"] = "⚡ Prioritize",
                ["💡 Tip del día"] = "💡 Tip of the day",
                ["Enviar"] = "Send",
                ["Pensando..."] = "Thinking...",

                // ── Respaldos ───────────────────────────────────────────────
                ["Respaldos del vault"] = "Vault backups",
                ["El vault se cifra con tu contraseña de respaldo antes de salir del equipo."] =
                    "The vault is encrypted with your backup password before leaving this device.",
                ["Carpeta"] = "Folder",
                ["Google Drive"] = "Google Drive",
                ["CARPETA DE RESPALDO"] = "BACKUP FOLDER",
                ["Elige una carpeta de OneDrive, Dropbox o Drive de escritorio: el cliente de sincronización sube los respaldos por su cuenta."] =
                    "Choose a OneDrive, Dropbox or desktop Drive folder: the sync client uploads the backups on its own.",
                ["Elegir carpeta…"] = "Choose folder…",
                ["Abrir carpeta"] = "Open folder",
                ["CREDENCIALES DE GOOGLE CLOUD"] = "GOOGLE CLOUD CREDENTIALS",
                ["Crea un cliente OAuth de tipo «Aplicación de escritorio» y pega aquí sus datos. Se guardan cifrados en este equipo."] =
                    "Create a Desktop app OAuth client and paste its details here. They are stored encrypted on this device.",
                ["CLIENT ID"] = "CLIENT ID",
                ["CLIENT SECRET"] = "CLIENT SECRET",
                ["Guardar credenciales"] = "Save credentials",
                ["Abrir Google Cloud Console"] = "Open Google Cloud Console",
                ["Conectar cuenta"] = "Connect account",
                ["Desconectar"] = "Disconnect",
                ["Credenciales"] = "Credentials",
                ["⬆ Respaldar ahora"] = "⬆ Back up now",
                ["↻ Actualizar"] = "↻ Refresh",
                ["Todavía no hay respaldos en esta carpeta."] =
                    "There are no backups in this folder yet.",
                ["Todavía no hay respaldos en Drive. Conecta la cuenta y pulsa «Respaldar ahora»."] =
                    "There are no backups on Drive yet. Connect the account and press “Back up now”.",
                ["DoItNow · Respaldos"] = "DoItNow · Backups",
                ["Restaurar este respaldo"] = "Restore this backup",
                ["Eliminar respaldo"] = "Delete backup",

                // ── Herramientas de documentos ──────────────────────────────
                ["Convertir"] = "Convert",
                ["Extraer tareas (IA)"] = "Extract tasks (AI)",
                ["Conversión local de documentos"] = "Local document conversion",
                ["PDF, Word, Excel, CSV, JSON, Markdown y texto. Nada se sube a internet."] =
                    "PDF, Word, Excel, CSV, JSON, Markdown and text. Nothing is uploaded to the internet.",
                ["Todo se procesa en tu equipo. Nada se sube a internet."] =
                    "Everything is processed on your device. Nothing is uploaded.",
                ["100% offline"] = "100% offline",
                ["Añadir archivos"] = "Add files",
                ["COLA"] = "QUEUE",
                ["Arrastra archivos aquí"] = "Drag files here",
                ["Vaciar"] = "Empty",
                ["Arrastra tus documentos aquí"] = "Drag your documents here",
                ["o pulsa «Añadir archivos». Se convierten en tu equipo."] =
                    "or press “Add files”. They are converted on your device.",
                ["VISTA PREVIA"] = "PREVIEW",
                ["Sin vista previa"] = "No preview",
                ["Convierte un archivo para ver el resultado."] =
                    "Convert a file to see the result.",
                ["Abrir archivo"] = "Open file",
                ["Cambiar"] = "Change",
                ["Restablecer"] = "Reset",
                ["Extrae tareas desde tus documentos"] = "Extract tasks from your documents",
                ["Carga un archivo de texto y la IA detectará las tareas accionables."] =
                    "Load a text file and AI will detect actionable tasks.",
                ["Seleccionar archivo"] = "Select file",
                ["VISTA PREVIA DEL CONTENIDO"] = "CONTENT PREVIEW",
                ["Arrastra un documento o pega el texto aquí"] =
                    "Drag a document or paste the text here",
                ["La vista previa aparecerá en este espacio."] =
                    "The preview will appear in this space.",
                ["Extraer tareas con IA"] = "Extract tasks with AI",
                ["Quitar de la cola"] = "Remove from queue",

                // ── Login / perfiles ────────────────────────────────────────
                ["Tu sistema operativo de productividad, en local."] =
                    "Your productivity operating system, locally.",
                ["Un perfil, una base de datos"] = "One profile, one database",
                ["Tareas, notas y chat separados por espacio."] =
                    "Tasks, notes and chat separated per workspace.",
                ["Bóveda cifrada por perfil"] = "Encrypted vault per profile",
                ["AES-256-GCM con contraseña maestra opcional."] =
                    "AES-256-GCM with optional master password.",
                ["Sin cuenta ni servidor"] = "No account or server",
                ["Todo se queda en este equipo."] = "Everything stays on this device.",
                ["PERFILES LOCALES"] = "LOCAL PROFILES",
                ["¿Quién está usando DoItNow?"] = "Who is using DoItNow?",
                ["Elige un perfil para continuar o crea uno nuevo."] =
                    "Choose a profile to continue or create a new one.",
                ["+  Crear perfil"] = "+  Create profile",
                ["←  Otros perfiles"] = "←  Other profiles",
                ["Perfil"] = "Profile",
                ["Protegido con contraseña"] = "Password protected",
                ["CONTRASEÑA"] = "PASSWORD",
                ["Entrar"] = "Sign in",
                ["Cambiar contraseña"] = "Change password",
                ["Quitar contraseña"] = "Remove password",
                ["Eliminar perfil"] = "Delete profile",

                // ── Papelera ────────────────────────────────────────────────
                ["DoItNow — Papelera"] = "DoItNow — Trash",
                ["Papelera"] = "Trash",
                ["Recupera lo que borraste por error o elimínalo definitivamente."] =
                    "Recover what you deleted by mistake or remove it for good.",
                ["Restaurar"] = "Restore",
                ["Eliminar definitivamente"] = "Delete permanently",
                ["La papelera está vacía"] = "The trash is empty",
                ["Lo que elimines aparecerá aquí hasta que vacíes la papelera."] =
                    "Anything you delete will appear here until you empty the trash.",
                ["Se conserva hasta que lo vacíes."] = "Kept until you empty it.",
                ["Vaciar papelera"] = "Empty trash",
                ["Restaura tareas, notas, entradas de bóveda y adjuntos que borraste por error."] =
                    "Restore tasks, notes, vault entries and attachments you deleted by mistake.",
                ["Abrir papelera"] = "Open trash",
                ["No se pudo eliminar el perfil"] = "Could not delete the profile",
                ["1 elemento"] = "1 item",
                ["{0} elementos"] = "{0} items",
                ["❌ No se pudo cargar la papelera: {0}"] = "❌ Could not load the trash: {0}",
                ["✓ Se restauró «{0}»."] = "✓ Restored \"{0}\".",
                ["❌ No se pudo restaurar: {0}"] = "❌ Could not restore: {0}",
                ["¿Eliminar «{0}» definitivamente? Esta acción no se puede deshacer."] =
                    "Delete \"{0}\" permanently? This action cannot be undone.",
                ["🗑 «{0}» eliminado definitivamente."] = "🗑 \"{0}\" permanently deleted.",
                ["¿Vaciar la papelera? Se eliminarán definitivamente todos los elementos. Esta acción no se puede deshacer."] =
                    "Empty the trash? All items will be permanently deleted. This action cannot be undone.",
                ["🗑 Papelera vaciada."] = "🗑 Trash emptied.",
                ["❌ No se pudo vaciar la papelera: {0}"] = "❌ Could not empty the trash: {0}",
                ["Tarea"] = "Task",
                ["Nota"] = "Note",
                ["Entrada de bóveda"] = "Vault entry",
                ["Adjunto"] = "Attachment",
                ["En «{0}»"] = "In \"{0}\"",
                ["Eliminado el {0}"] = "Deleted on {0}",
                ["Variable"] = "Variable",
                ["Nuevo perfil"] = "New profile",
                ["Cada perfil guarda sus tareas, notas y bóveda en su propia base."] =
                    "Each profile keeps its tasks, notes and vault in its own database.",
                ["NOMBRE"] = "NAME",
                ["CONTRASEÑA (OPCIONAL)"] = "PASSWORD (OPTIONAL)",
                ["Mínimo 8 caracteres. Déjalo vacío para entrar sin contraseña."] =
                    "At least 8 characters. Leave it empty to sign in without a password.",
                ["REPITE LA CONTRASEÑA"] = "REPEAT PASSWORD",
                ["Crear y entrar"] = "Create and sign in",
                ["La contraseña bloquea el acceso a la app; no cifra toda la base de datos. La bóveda tiene su propio cifrado."] =
                    "The password locks access to the app; it does not encrypt the whole database. The vault has its own encryption.",
                ["DoItNow · Perfiles"] = "DoItNow · Profiles",

                // ── Notas de código ─────────────────────────────────────────
                ["AvalonEdit · offline"] = "AvalonEdit · offline",
                ["Pega fragmentos con resaltado de sintaxis, números de línea y exportación a archivos reales."] =
                    "Paste snippets with syntax highlighting, line numbers and export to real files.",
                ["Buscar notas..."] = "Search notes...",
                ["MIS NOTAS"] = "MY NOTES",
                ["Tu bloc de notas de código"] = "Your code notebook",
                ["Crea una nota, pega el fragmento y elige el lenguaje. El editor añade números de línea y resaltado de sintaxis."] =
                    "Create a note, paste the snippet and choose the language. The editor adds line numbers and syntax highlighting.",
                ["Selecciona o crea una nota"] = "Select or create a note",
                ["El editor detecta el lenguaje y resalta la sintaxis automáticamente."] =
                    "The editor detects the language and highlights the syntax automatically.",
                ["TÍTULO DE LA NOTA"] = "NOTE TITLE",
                ["LENGUAJE"] = "LANGUAGE",
                ["+ Nueva nota"] = "+ New note",
                ["+ Crear primera nota"] = "+ Create first note",
                ["Copiar contenido"] = "Copy content",
                ["Duplicar nota"] = "Duplicate note",
                ["Exportar archivo"] = "Export file",
                ["Eliminar nota"] = "Delete note",

                // ── Contraseña ──────────────────────────────────────────────
                ["Contraseña"] = "Password",
                ["Confirmar"] = "Confirm",
                ["DoItNow · Seguridad"] = "DoItNow · Security",

                // ── Ajustes ─────────────────────────────────────────────────
                ["Configuración del Sistema"] = "System Settings",
                ["Personaliza la apariencia, la arquitectura de IA (Híbrida: Local con Ollama o Nube ultrarrápida con Groq) y la base de datos."] =
                    "Customize the appearance, the AI architecture (Hybrid: local with Ollama or ultra-fast cloud with Groq) and the database.",
                ["Apariencia"] = "Appearance",
                ["Elige el tema visual. El cambio se aplica al instante y se guarda automáticamente."] =
                    "Choose the visual theme. Changes apply instantly and are saved automatically.",
                ["Idioma"] = "Language",
                ["Cambia el idioma de la interfaz al instante."] =
                    "Switch the interface language instantly.",
                ["Arquitectura del Motor de IA"] = "AI Engine Architecture",
                ["MODO DE OPERACIÓN"] = "OPERATING MODE",
                ["• 'Auto': Usa Ollama local si está activo; si no, hace fallback automático a la nube rápida para que cualquier reclutador o usuario pueda probarlo sin instalar nada."] =
                    "• 'Auto': uses local Ollama when available; otherwise falls back to the fast cloud so any recruiter or user can try it without installing anything.",
                ["Groq Cloud (Nube Gratuita - Ideal para Portafolio)"] =
                    "Groq Cloud (Free Cloud - Great for Portfolios)",
                ["🔑 Obtener clave gratis en console.groq.com ↗"] =
                    "🔑 Get a free key at console.groq.com ↗",
                ["API KEY DE GROQ"] = "GROQ API KEY",
                ["Responde a más de 500 palabras/segundo usando GPT-OSS 120B sin consumir RAM en la máquina del usuario."] =
                    "Responds at over 500 words/second using GPT-OSS 120B without using RAM on the user's machine.",
                ["Ollama (Servidor Local Privado)"] = "Ollama (Private Local Server)",
                ["ENDPOINT LOCAL (DEFAULT: http://localhost:11434)"] =
                    "LOCAL ENDPOINT (DEFAULT: http://localhost:11434)",
                ["MODELO LOCAL"] = "LOCAL MODEL",
                ["Detectar Modelos"] = "Detect Models",
                ["Base de Datos Local (SQLite)"] = "Local Database (SQLite)",
                ["UBICACIÓN DEL ARCHIVO DE BASE DE DATOS"] = "DATABASE FILE LOCATION",
                ["Abrir Carpeta"] = "Open Folder",
                ["Datos de demostración"] = "Demo data",
                ["Rellena la agenda con tareas realistas (idempotente) para probar filtros, métricas y capturar el portafolio con la app llena."] =
                    "Fill the agenda with realistic tasks (idempotent) to test filters, metrics and capture the portfolio with a full app.",
                ["Cargar demo"] = "Load demo",
                ["Guardar Configuración"] = "Save Settings",
                ["Mostrar u ocultar la clave"] = "Show or hide the key",

                // ── Vault ───────────────────────────────────────────────────
                ["Guarda API keys, tokens y contraseñas cifradas con AES-GCM. Se muestran solo cuando tú lo pides."] =
                    "Store API keys, tokens and passwords encrypted with AES-GCM. They are shown only when you ask.",
                ["Bóveda bloqueada"] = "Vault locked",
                ["Introduce tu contraseña maestra para descifrar tus claves."] =
                    "Enter your master password to decrypt your keys.",
                ["CONTRASEÑA MAESTRA"] = "MASTER PASSWORD",
                ["La contraseña maestra no se guarda en disco. Si la olvidas, las claves no se pueden recuperar."] =
                    "The master password is not saved to disk. If you forget it, the keys cannot be recovered.",
                ["TUS CLAVES"] = "YOUR KEYS",
                ["Buscar claves..."] = "Search keys...",
                ["Tu bóveda está vacía"] = "Your vault is empty",
                ["Guarda aquí tus API keys, tokens y contraseñas. Cada entrada se cifra con AES-256-GCM antes de tocar el disco."] =
                    "Store your API keys, tokens and passwords here. Each entry is encrypted with AES-256-GCM before touching the disk.",
                ["Selecciona una clave"] = "Select a key",
                ["Elige una entrada de la lista o crea una nueva. El secreto permanece oculto hasta que lo reveles."] =
                    "Choose an entry from the list or create a new one. The secret stays hidden until you reveal it.",
                ["🛡 Protegida por Windows (DPAPI). Configura una contraseña maestra para exportar e importar en otros equipos."] =
                    "🛡 Protected by Windows (DPAPI). Set a master password to export and import on other devices.",
                ["TÍTULO"] = "TITLE",
                ["TIPO"] = "TYPE",
                ["USUARIO / CUENTA"] = "USER / ACCOUNT",
                ["URL / SERVICIO"] = "URL / SERVICE",
                ["SECRETO / TOKEN"] = "SECRET / TOKEN",
                ["NOTAS (SE CIFRAN TAMBIÉN)"] = "NOTES (ALSO ENCRYPTED)",
                ["ARCHIVOS ADJUNTOS"] = "ATTACHMENTS",
                ["Adjunta archivos cifrados: credenciales de AWS, certificados, JSON de servicio… Máximo 10 MB por archivo."] =
                    "Attach encrypted files: AWS credentials, certificates, service JSON… Up to 10 MB per file.",
                [" · cifrado AES-GCM"] = " · AES-GCM encrypted",
                ["⬆ Exportar"] = "⬆ Export",
                ["⬇ Importar"] = "⬇ Import",
                ["🗄 Respaldos"] = "🗄 Backups",
                ["🔐 Activar contraseña"] = "🔐 Enable password",
                ["🔑 Cambiar contraseña"] = "🔑 Change password",
                ["Quitar"] = "Remove",
                ["🔒 Bloquear"] = "🔒 Lock",
                ["+ Nueva clave"] = "+ New key",
                ["Desbloquear bóveda"] = "Unlock vault",
                ["+ Crear primera clave"] = "+ Create first key",
                ["📎 Adjuntar archivo"] = "📎 Attach file",
                ["💾 Guardar clave"] = "💾 Save key",
                ["🗑 Eliminar"] = "🗑 Delete",
                ["Importar credenciales de AWS (CSV de IAM o archivo credentials)"] =
                    "Import AWS credentials (IAM CSV or credentials file)",
                ["Importar variables de un archivo .env como entradas cifradas"] =
                    "Import variables from a .env file as encrypted entries",
                ["Respaldar el vault cifrado en una carpeta o en Google Drive"] =
                    "Back up the encrypted vault to a folder or Google Drive",
                ["Copiar usuario"] = "Copy username",
                ["Mostrar u ocultar el secreto"] = "Show or hide the secret",
                ["Copiar secreto"] = "Copy secret",
                ["Guardar una copia descifrada"] = "Save a decrypted copy",
                ["Eliminar adjunto"] = "Delete attachment",

                // ── Ajustes (mensajes de C#) ────────────────────────────────
                ["Sin clave configurada"] = "No key configured",
                ["⚠️ Error al cargar configuración: {0}"] = "⚠️ Error loading settings: {0}",
                ["Comprobando servicios de IA..."] = "Checking AI services...",
                ["Estado actual: {0}"] = "Current status: {0}",
                ["⚠️ No se pudieron listar modelos: {0}"] =
                    "⚠️ Could not list models: {0}",
                ["Guardando configuración..."] = "Saving settings...",
                ["✓ ¡Guardado exitosamente! {0}"] = "✓ Saved successfully! {0}",
                ["❌ Error al guardar: {0}"] = "❌ Error saving: {0}",
                ["Cargando datos de demostración..."] = "Loading demo data...",
                ["✓ Se añadieron {0} tareas de demostración."] =
                    "✓ Added {0} demo tasks.",
                ["ℹ️ Los datos de demostración ya estaban cargados."] =
                    "ℹ️ Demo data was already loaded.",
                ["{0} tareas de demo añadidas"] = "{0} demo tasks added",
                ["La demo ya estaba cargada"] = "Demo was already loaded",
                ["❌ No se pudieron cargar los datos demo: {0}"] =
                    "❌ Could not load demo data: {0}",
                ["No se pudo abrir el navegador: {0}"] =
                    "Could not open the browser: {0}",
                ["No se pudo abrir la carpeta: {0}"] =
                    "Could not open the folder: {0}",

                // ── Bóveda: estados y acciones ──────────────────────────────
                ["Cargando bóveda..."] = "Loading vault...",
                ["Sin claves todavía"] = "No keys yet",
                ["Crea tu primera entrada y se cifrará al guardarla."] =
                    "Create your first entry and it will be encrypted when saved.",
                ["Sin secreto"] = "No secret",
                ["Desbloqueada · contraseña maestra"] = "Unlocked · master password",
                ["Bloqueada · contraseña maestra"] = "Locked · master password",
                ["Protegida por Windows (DPAPI)"] = "Protected by Windows (DPAPI)",
                ["🔐 Contraseña maestra"] = "🔐 Master password",
                ["🛡 DPAPI de Windows"] = "🛡 Windows DPAPI",
                ["✓ Bóveda desbloqueada. Tus claves están disponibles."] =
                    "✓ Vault unlocked. Your keys are available.",
                ["✓ Bóveda protegida por Windows. Configura una contraseña maestra cuando quieras."] =
                    "✓ Vault protected by Windows. Set a master password whenever you like.",
                ["Introduce tu contraseña maestra para desbloquear la bóveda."] =
                    "Enter your master password to unlock the vault.",
                ["❌ No se pudo inicializar la bóveda: {0}"] =
                    "❌ Could not initialize the vault: {0}",
                ["⚠️ {0}"] = "⚠️ {0}",
                ["Sin resultados"] = "No results",
                ["Prueba con otro término de búsqueda."] = "Try another search term.",
                ["Escribe la contraseña maestra."] = "Enter the master password.",
                ["Contraseña incorrecta. Inténtalo de nuevo."] = "Incorrect password. Try again.",
                ["⚠️ No se pudo desbloquear la bóveda."] = "⚠️ Could not unlock the vault.",
                ["✓ Bóveda desbloqueada."] = "✓ Vault unlocked.",
                ["Bóveda desbloqueada"] = "Vault unlocked",
                ["Seguridad"] = "Security",
                ["🔒 Bóveda bloqueada."] = "🔒 Vault locked.",
                ["Nueva entrada. Completa los campos y guarda."] =
                    "New entry. Fill in the fields and save.",
                ["⚠️ El título es obligatorio."] = "⚠️ Title is required.",
                ["⚠️ Añade al menos el secreto, una nota o un archivo."] =
                    "⚠️ Add at least the secret, a note or a file.",
                ["✓ Entrada cifrada y guardada correctamente."] =
                    "✓ Entry encrypted and saved successfully.",
                ["Clave guardada"] = "Key saved",
                ["Bóveda"] = "Vault",
                ["❌ No se pudo guardar: {0}"] = "❌ Could not save: {0}",
                ["Eliminar entrada"] = "Delete entry",
                ["¿Eliminar '{0}' de la bóveda? Esta acción no se puede deshacer."] =
                    "Delete '{0}' from the vault? This action cannot be undone.",
                ["🗑 Entrada eliminada."] = "🗑 Entry deleted.",
                ["Entrada eliminada"] = "Entry deleted",
                ["❌ No se pudo eliminar: {0}"] = "❌ Could not delete: {0}",
                ["📋 Secreto copiado al portapapeles."] = "📋 Secret copied to clipboard.",
                ["Secreto copiado"] = "Secret copied",
                ["Portapapeles"] = "Clipboard",
                ["⚠️ No se pudo copiar: {0}"] = "⚠️ Could not copy: {0}",
                ["📋 Usuario copiado al portapapeles."] = "📋 Username copied to clipboard.",
                ["Configurar contraseña maestra"] = "Set master password",
                ["Una sola contraseña desbloqueará toda la bóveda. No se puede recuperar: guárdala en un lugar seguro."] =
                    "A single password will unlock the whole vault. It cannot be recovered: keep it somewhere safe.",
                ["🔐 Contraseña maestra configurada. La bóveda ya no depende solo de Windows."] =
                    "🔐 Master password set. The vault no longer relies only on Windows.",
                ["Contraseña maestra activada"] = "Master password enabled",
                ["❌ No se pudo configurar la contraseña: {0}"] =
                    "❌ Could not set the password: {0}",
                ["Contraseña actual"] = "Current password",
                ["Introduce tu contraseña maestra actual para cambiarla."] =
                    "Enter your current master password to change it.",
                ["Nueva contraseña maestra"] = "New master password",
                ["Elige una contraseña nueva. Se volverán a cifrar todas las entradas."] =
                    "Choose a new password. All entries will be re-encrypted.",
                ["⚠️ La contraseña actual es incorrecta."] = "⚠️ The current password is incorrect.",
                ["Contraseña incorrecta"] = "Incorrect password",
                ["La contraseña actual no coincide."] = "The current password does not match.",
                ["🔐 Contraseña maestra actualizada y entradas re-cifradas."] =
                    "🔐 Master password updated and entries re-encrypted.",
                ["Contraseña actualizada"] = "Password updated",
                ["❌ No se pudo cambiar la contraseña: {0}"] =
                    "❌ Could not change the password: {0}",
                ["Quitar contraseña maestra"] = "Remove master password",
                ["La bóveda volverá a protegerse solo con DPAPI de Windows. ¿Continuar?"] =
                    "The vault will be protected only by Windows DPAPI again. Continue?",
                ["🛡 Contraseña eliminada. La bóveda usa DPAPI de Windows."] =
                    "🛡 Password removed. The vault uses Windows DPAPI.",
                ["Contraseña maestra eliminada"] = "Master password removed",
                ["❌ No se pudo quitar la contraseña: {0}"] =
                    "❌ Could not remove the password: {0}",

                // ── Bóveda: exportar, importar y adjuntos ───────────────────
                ["Exportar bóveda cifrada"] = "Export encrypted vault",
                ["Bóveda DoItNow (*.ditvault)|*.ditvault|Todos los archivos (*.*)|*.*"] =
                    "DoItNow vault (*.ditvault)|*.ditvault|All files (*.*)|*.*",
                ["Contraseña de exportación"] = "Export password",
                ["El archivo se cifrará con esta contraseña. La necesitarás para importarlo en otro equipo."] =
                    "The file will be encrypted with this password. You will need it to import it on another device.",
                ["✓ Bóveda exportada a {0}."] = "✓ Vault exported to {0}.",
                ["Exportación cifrada creada"] = "Encrypted export created",
                ["❌ No se pudo exportar: {0}"] = "❌ Could not export: {0}",
                ["Importar bóveda cifrada"] = "Import encrypted vault",
                ["Contraseña de importación"] = "Import password",
                ["Introduce la contraseña con la que se cifró el archivo."] =
                    "Enter the password the file was encrypted with.",
                ["✓ {0} entradas importadas y re-cifradas con esta bóveda."] =
                    "✓ {0} entries imported and re-encrypted with this vault.",
                ["{0} entradas importadas"] = "{0} entries imported",
                ["❌ No se pudo importar: {0}"] = "❌ Could not import: {0}",
                ["Importación fallida"] = "Import failed",
                ["Adjuntar archivo a la bóveda"] = "Attach file to the vault",
                ["Todos los archivos (*.*)|*.*"] = "All files (*.*)|*.*",
                ["⚠️ El archivo supera el límite de {0} MB."] =
                    "⚠️ The file exceeds the {0} MB limit.",
                ["Archivo demasiado grande"] = "File too large",
                ["El límite por archivo es de {0} MB."] = "The per-file limit is {0} MB.",
                ["📎 '{0}' listo. Se cifrará al guardar la clave."] =
                    "📎 '{0}' ready. It will be encrypted when you save the key.",
                ["📎 '{0}' cifrado y adjuntado."] = "📎 '{0}' encrypted and attached.",
                ["Archivo cifrado y adjuntado"] = "File encrypted and attached",
                ["❌ No se pudo adjuntar el archivo: {0}"] =
                    "❌ Could not attach the file: {0}",
                ["Guardar archivo descifrado"] = "Save decrypted file",
                ["✓ Archivo guardado en {0}."] = "✓ File saved to {0}.",
                ["Archivo descifrado guardado"] = "Decrypted file saved",
                ["❌ No se pudo guardar el archivo: {0}"] =
                    "❌ Could not save the file: {0}",
                ["No se pudo guardar"] = "Could not save",
                ["Eliminar archivo"] = "Delete file",
                ["🗑 Archivo adjunto eliminado."] = "🗑 Attachment deleted.",
                ["❌ No se pudo eliminar el archivo: {0}"] =
                    "❌ Could not delete the file: {0}",

                // ── Bóveda: AWS, .env y respaldos ───────────────────────────
                ["Importar credenciales de AWS"] = "Import AWS credentials",
                ["Credenciales de AWS (*.csv;*.ini;*credentials)|*.csv;*.ini;*credentials|Todos los archivos (*.*)|*.*"] =
                    "AWS credentials (*.csv;*.ini;*credentials)|*.csv;*.ini;*credentials|All files (*.*)|*.*",
                ["⚠️ No se encontraron credenciales válidas en el archivo."] =
                    "⚠️ No valid credentials were found in the file.",
                ["Sin credenciales"] = "No credentials",
                ["El archivo no parece un CSV de claves de IAM ni un archivo credentials de AWS."] =
                    "The file does not look like an IAM access keys CSV or an AWS credentials file.",
                ["✓ {0} clave(s) de AWS importadas y archivo original adjuntado."] =
                    "✓ {0} AWS key(s) imported and original file attached.",
                ["✓ {0} clave(s) de AWS importadas."] = "✓ {0} AWS key(s) imported.",
                ["{0} clave(s) de AWS importadas"] = "{0} AWS key(s) imported",
                ["❌ No se pudo importar AWS: {0}"] = "❌ Could not import AWS: {0}",
                ["Importación de AWS fallida"] = "AWS import failed",
                ["✓ Bóveda actualizada desde un respaldo."] = "✓ Vault updated from a backup.",
                ["❌ No se pudieron abrir los respaldos: {0}"] =
                    "❌ Could not open the backups: {0}",
                ["Importar variables de entorno"] = "Import environment variables",
                ["Archivos .env (*.env;*.env.*)|*.env;*.env.*|Todos los archivos (*.*)|*.*"] =
                    "Env files (*.env;*.env.*)|*.env;*.env.*|All files (*.*)|*.*",
                ["⚠️ No se encontraron variables válidas en el archivo."] =
                    "⚠️ No valid variables were found in the file.",
                ["Sin variables"] = "No variables",
                ["El archivo no contiene líneas con el formato CLAVE=valor."] =
                    "The file does not contain lines in KEY=value format.",
                [" y {0} más"] = " and {0} more",
                ["Se encontraron {0} variable(s) en {1}:\n\n{2}\n\nSe guardarán cifradas en la bóveda. Las entradas con el mismo nombre se actualizan."] =
                    "Found {0} variable(s) in {1}:\n\n{2}\n\nThey will be stored encrypted in the vault. Entries with the same name are updated.",
                ["Importación cancelada."] = "Import cancelled.",
                ["{0} nueva(s), {1} actualizada(s)"] = "{0} new, {1} updated",
                ["{0} nueva(s)"] = "{0} new",
                ["✓ {0} desde .env y archivo original adjuntado."] =
                    "✓ {0} from .env and original file attached.",
                ["✓ {0} desde .env."] = "✓ {0} from .env.",
                ["{0} variable(s) importadas"] = "{0} variable(s) imported",
                ["❌ No se pudo importar el archivo .env: {0}"] =
                    "❌ Could not import the .env file: {0}",
                ["Importación .env fallida"] = "Env import failed",

                // ── Respaldos: carpeta y Google Drive ───────────────────────
                ["Conectado a Google Drive"] = "Connected to Google Drive",
                ["Sin conectar"] = "Not connected",
                ["Sin carpeta configurada"] = "No folder configured",
                ["RESPALDOS EN DRIVE"] = "DRIVE BACKUPS",
                ["RESPALDOS EN LA CARPETA"] = "FOLDER BACKUPS",
                ["Solo se accede a la carpeta oculta appDataFolder de DoItNow."] =
                    "Only DoItNow's hidden appDataFolder is accessed.",
                ["Elige una carpeta de OneDrive, Dropbox o Drive de escritorio para que se sincronice sola."] =
                    "Choose a OneDrive, Dropbox or desktop Drive folder so it syncs on its own.",
                ["Elegir carpeta de respaldo"] = "Choose backup folder",
                ["La carpeta todavía no existe."] = "The folder does not exist yet.",
                ["Conecta la cuenta y pulsa «Respaldar ahora» para crear el primero."] =
                    "Connect the account and press “Back up now” to create the first one.",
                ["Pulsa «Respaldar ahora» para crear el primer respaldo."] =
                    "Press “Back up now” to create the first backup.",
                ["{0} respaldo(s) disponibles."] = "{0} backup(s) available.",
                ["Desbloquea la bóveda antes de respaldarla."] =
                    "Unlock the vault before backing it up.",
                ["Contraseña del respaldo"] = "Backup password",
                ["El respaldo se cifra con esta contraseña antes de guardarlo. La necesitarás para restaurarlo."] =
                    "The backup is encrypted with this password before it is stored. You will need it to restore it.",
                ["Cifrando y guardando el respaldo…"] = "Encrypting and saving the backup…",
                ["Respaldo creado: {0} ({1})."] = "Backup created: {0} ({1}).",
                ["Respaldo cifrado creado"] = "Encrypted backup created",
                ["Respaldos"] = "Backups",
                ["No se pudo crear el respaldo: {0}"] = "Could not create the backup: {0}",
                ["Desbloquea la bóveda antes de restaurar."] = "Unlock the vault before restoring.",
                ["Restaurar respaldo"] = "Restore backup",
                ["Se importarán las entradas de «{0}» en la bóveda actual.\n\nLas entradas con el mismo nombre se actualizan; el resto se conserva."] =
                    "Entries from “{0}” will be imported into the current vault.\n\nEntries with the same name are updated; the rest are kept.",
                ["Introduce la contraseña con la que se cifró este respaldo."] =
                    "Enter the password this backup was encrypted with.",
                ["Descargando y descifrando el respaldo…"] = "Downloading and decrypting the backup…",
                ["{0} entrada(s) restauradas desde {1}."] = "{0} entry(ies) restored from {1}.",
                ["{0} entradas restauradas"] = "{0} entries restored",
                ["No se pudo restaurar: {0}"] = "Could not restore: {0}",
                ["¿Eliminar «{0}»? Esta acción no se puede deshacer."] =
                    "Delete “{0}”? This action cannot be undone.",
                ["Respaldo eliminado."] = "Backup deleted.",
                ["No se pudo eliminar: {0}"] = "Could not delete: {0}",
                ["Completa el Client ID y el Client Secret."] =
                    "Fill in the Client ID and Client Secret.",
                ["Credenciales guardadas. Ahora conecta tu cuenta."] =
                    "Credentials saved. Now connect your account.",
                ["Credenciales de Google guardadas"] = "Google credentials saved",
                ["No se pudieron guardar las credenciales: {0}"] =
                    "Could not save the credentials: {0}",
                ["Guarda primero las credenciales de Google."] =
                    "Save the Google credentials first.",
                ["Esperando la autorización en el navegador…"] =
                    "Waiting for authorization in the browser…",
                ["Cuenta conectada. Ya puedes crear respaldos."] =
                    "Account connected. You can create backups now.",
                ["Cuenta de Google conectada"] = "Google account connected",
                ["Cuenta desconectada. Los respaldos siguen en tu Drive."] =
                    "Account disconnected. Backups remain in your Drive.",
                ["No se pudo desconectar: {0}"] = "Could not disconnect: {0}",
                ["Cambiar el Client ID desconecta la cuenta actual."] =
                    "Changing the Client ID disconnects the current account.",
                ["Conecta tu cuenta de Google primero."] = "Connect your Google account first.",
                ["Elige una carpeta de respaldo."] = "Choose a backup folder.",

                // ── Notas de código ─────────────────────────────────────────
                ["Cargando notas..."] = "Loading notes...",
                ["Sin notas"] = "No notes",
                ["Crea una nota y pega tu código."] = "Create a note and paste your code.",
                ["● Sin guardar"] = "● Unsaved",
                ["✓ Guardado"] = "✓ Saved",
                ["Crear nota"] = "Create note",
                ["{0} · {1} líneas · {2} caracteres"] = "{0} · {1} lines · {2} characters",
                ["📝 {0} · {1}"] = "📝 {0} · {1}",
                ["Sin título"] = "Untitled",
                ["No hay notas todavía. Crea la primera con «Nueva nota»."] =
                    "No notes yet. Create the first one with “New note”.",
                ["❌ No se pudieron cargar las notas: {0}"] = "❌ Could not load notes: {0}",
                ["Nueva nota"] = "New note",
                ["Nueva nota. Pega tu código o texto y guarda."] =
                    "New note. Paste your code or text and save.",
                ["✓ Nota guardada · {0} · {1} caracteres."] =
                    "✓ Note saved · {0} · {1} characters.",
                ["Nota guardada"] = "Note saved",
                ["❌ No se pudo guardar la nota: {0}"] = "❌ Could not save the note: {0}",
                ["¿Eliminar '{0}'? Esta acción no se puede deshacer."] =
                    "Delete '{0}'? This action cannot be undone.",
                ["🗑 Nota eliminada."] = "🗑 Note deleted.",
                ["Nota eliminada"] = "Note deleted",
                ["❌ No se pudo eliminar la nota: {0}"] = "❌ Could not delete the note: {0}",
                ["{0} (copia)"] = "{0} (copy)",
                ["📄 Nota duplicada."] = "📄 Note duplicated.",
                ["Nota duplicada"] = "Note duplicated",
                ["❌ No se pudo duplicar: {0}"] = "❌ Could not duplicate: {0}",
                ["📋 Contenido copiado al portapapeles."] = "📋 Content copied to clipboard.",
                ["Código copiado"] = "Code copied",
                ["Exportar nota"] = "Export note",
                ["Archivo {0} (*{1})|*{1}|Todos los archivos (*.*)|*.*"] =
                    "File {0} (*{1})|*{1}|All files (*.*)|*.*",
                ["✓ Nota exportada a {0}."] = "✓ Note exported to {0}.",
                ["Nota exportada"] = "Note exported",
                ["Archivo"] = "File",

                // ── Herramientas de documentos ──────────────────────────────
                ["Junto al archivo original"] = "Next to the original file",
                ["Añade archivos para empezar. Nada sale de tu equipo."] =
                    "Add files to start. Nothing leaves your device.",
                ["Sin archivo seleccionado"] = "No file selected",
                ["Ningún archivo seleccionado"] = "No file selected",
                ["Selecciona o arrastra un archivo de texto o notas para procesar."] =
                    "Select or drag a text or notes file to process.",
                ["Añadir documentos"] = "Add documents",
                ["{0} archivo(s) en cola."] = "{0} file(s) queued.",
                [" {0} omitido(s) ({1}{2})."] = " {0} skipped ({1}{2}).",
                ["Carpeta de destino"] = "Destination folder",
                ["Convirtiendo…"] = "Converting…",
                ["Convirtiendo {0}…"] = "Converting {0}…",
                ["Listo"] = "Done",
                ["{0} archivo(s) convertido(s)."] = "{0} file(s) converted.",
                ["{0} convertido(s) · {1} con error."] = "{0} converted · {1} failed.",
                ["Conversión completada"] = "Conversion complete",
                ["Seleccionar documento"] = "Select document",
                ["El documento no contiene texto extraíble."] =
                    "The document contains no extractable text.",
                ["✓ Archivo cargado ({0} palabras). Listo para analizar."] =
                    "✓ File loaded ({0} words). Ready to analyze.",
                ["⚠ Error al leer archivo: {0}"] = "⚠ Error reading file: {0}",
                ["⚠ Primero debes cargar un archivo o pegar texto."] =
                    "⚠ Load a file or paste text first.",
                ["La IA está analizando el documento y extrayendo tareas pendientes…"] =
                    "AI is analyzing the document and extracting pending tasks…",
                ["Generada por IA desde el archivo '{0}'"] =
                    "Generated by AI from file '{0}'",
                ["✓ Se crearon {0} tareas automáticamente en tu lista."] =
                    "✓ {0} tasks were created automatically in your list.",
                ["La IA analizó el texto pero no encontró tareas explícitas."] =
                    "AI analyzed the text but found no explicit tasks.",
                ["⚠ Error de IA: {0}"] = "⚠ AI error: {0}",

                // ── Chat / asistente ────────────────────────────────────────
                ["Comprobando conexión con Ollama..."] = "Checking Ollama connection...",
                ["¡Hola! Soy tu asistente de productividad. Puedo ayudarte a planificar tu día, estructurar tareas grandes en subtareas o sugerirte cómo organizar tus prioridades. ¿En qué te gustaría enfocarte hoy?"] =
                    "Hi! I'm your productivity assistant. I can help you plan your day, break large tasks into subtasks or suggest how to organize your priorities. What would you like to focus on today?",
                ["❌ Error al procesar: {0}"] = "❌ Error processing: {0}",
                ["Chat reiniciado. ¿En qué te puedo ayudar hoy?"] =
                    "Chat restarted. How can I help you today?",
                ["⚡ Groq Cloud Activo ({0})"] = "⚡ Groq Cloud active ({0})",
                ["⚠️ Ingresa tu API Key de Groq en Configuración"] =
                    "⚠️ Enter your Groq API key in Settings",
                ["🟢 Ollama Local ({0})"] = "🟢 Local Ollama ({0})",
                ["🔴 Ollama desconectado. Ejecuta 'ollama serve'"] =
                    "🔴 Ollama disconnected. Run 'ollama serve'",
                ["⚡ Groq Cloud Fallback ({0})"] = "⚡ Groq Cloud fallback ({0})",
                ["ℹ️ Inicia Ollama o ingresa API Key en Configuración"] =
                    "ℹ️ Start Ollama or enter an API key in Settings",
                ["⚠️ No se detectó conexión con la IA.\n\n• Opción 1: Ejecuta 'ollama serve' en tu PC si tienes Ollama instalado.\n• Opción 2: Ve a 'Configuración' e ingresa una clave gratuita de Groq (console.groq.com) para usar la IA en la nube sin instalar nada."] =
                    "⚠️ No AI connection was detected.\n\n• Option 1: Run 'ollama serve' on your PC if you have Ollama installed.\n• Option 2: Go to 'Settings' and enter a free Groq key (console.groq.com) to use cloud AI without installing anything.",
                ["Error en Ollama (código {0}): {1}"] = "Ollama error (code {0}): {1}",
                ["Error de conexión con Ollama: {0}"] = "Ollama connection error: {0}",
                ["⚠️ Por favor ingresa tu API Key gratuita de Groq en Configuración."] =
                    "⚠️ Please enter your free Groq API key in Settings.",
                ["⌛ Groq tardó demasiado en responder. Inténtalo de nuevo."] =
                    "⌛ Groq took too long to respond. Try again.",
                ["🌐 No pude conectar con Groq Cloud: {0}"] =
                    "🌐 Could not connect to Groq Cloud: {0}",
                ["🔑 Tu API Key de Groq no es válida o no tiene permisos. Revísala en Configuración."] =
                    "🔑 Your Groq API key is invalid or lacks permissions. Check it in Settings.",
                ["⏳ Groq está limitando las solicitudes. Espera unos segundos e inténtalo de nuevo."] =
                    "⏳ Groq is rate limiting requests. Wait a few seconds and try again.",
                ["🧩 El modelo de Groq configurado no está disponible. Revisa los modelos activos en console.groq.com/docs/models."] =
                    "🧩 The configured Groq model is not available. Check the active models at console.groq.com/docs/models.",
                ["🧩 Groq no reconoce el modelo solicitado. Revisa los modelos activos en console.groq.com/docs/models."] =
                    "🧩 Groq does not recognize the requested model. Check the active models at console.groq.com/docs/models.",
                ["⚠️ Groq no pudo completar la solicitud ({0})."] =
                    "⚠️ Groq could not complete the request ({0}).",
                ["⚠️ Groq respondió con un error ({0}): {1}"] =
                    "⚠️ Groq returned an error ({0}): {1}",

                // ── Perfiles y ventana principal ────────────────────────────
                ["Crea tu primer perfil para empezar."] =
                    "Create your first profile to get started.",
                ["El nombre debe tener al menos 2 caracteres."] =
                    "The name must be at least 2 characters long.",
                ["La contraseña debe tener al menos {0} caracteres."] =
                    "The password must be at least {0} characters long.",
                ["Las contraseñas no coinciden."] = "The passwords do not match.",
                ["Escribe una contraseña."] = "Enter a password.",
                ["Usa al menos 8 caracteres para mayor seguridad."] =
                    "Use at least 8 characters for better security.",
                ["Nueva contraseña para {0}."] = "New password for {0}.",
                ["Contraseña actualizada."] = "Password updated.",
                ["¿Quitar la contraseña de «{0}»?\n\nEl perfil se abrirá directamente desde la lista, sin pedir contraseña."] =
                    "Remove the password for “{0}”?\n\nThe profile will open directly from the list, without asking for a password.",
                ["No se pudo quitar la contraseña: {0}"] =
                    "Could not remove the password: {0}",
                ["¿Eliminar el perfil «{0}» y todos sus datos?\n\nSe borrarán sus tareas, notas, historial de chat y bóveda. Esta acción no se puede deshacer."] =
                    "Delete the profile “{0}” and all its data?\n\nIts tasks, notes, chat history and vault will be erased. This action cannot be undone.",
                ["No se pudo eliminar el perfil: {0}"] = "Could not delete the profile: {0}",
                ["No se pudo abrir el perfil"] = "Could not open the profile",
                ["No se pudo preparar la sesión de «{0}».\n\n{1}"] =
                    "Could not prepare the session for “{0}”.\n\n{1}",
                ["Sin contraseña"] = "No password",
                ["Aún no has entrado con este perfil"] =
                    "You have not signed in with this profile yet",
                ["Última sesión: {0}"] = "Last session: {0}",
                ["Invitado"] = "Guest",
                ["Sin sesión"] = "No session",
                ["Tema de la aplicación"] = "App theme",
                ["Tema {0} activado"] = "Theme {0} enabled",
                ["Tema actualizado"] = "Theme updated",
                ["Última sección abierta"] = "Last open section",
                ["🏠  Dashboard"] = "🏠  Dashboard",
                ["✅  Mis tareas"] = "✅  My tasks",
                ["📝  Notas de código"] = "📝  Code notes",
                ["🔐  Bóveda de claves"] = "🔐  Key vault",
                ["🤖  Asistente IA"] = "🤖  AI assistant",
                ["⚙️  Configuración"] = "⚙️  Settings",
                ["tu perfil"] = "your profile",
                ["¿Cerrar la sesión de «{0}»?\n\nTus datos se guardan y podrás volver a entrar desde la pantalla de perfiles."] =
                    "Sign out of “{0}”?\n\nYour data is saved and you can sign in again from the profiles screen.",

                // ── Dashboard, tareas y filtros ─────────────────────────────
                ["¡Buenos días! 🌅"] = "Good morning! 🌅",
                ["¡Buenas tardes! ☀️"] = "Good afternoon! ☀️",
                ["¡Buenas noches! 🌙"] = "Good evening! 🌙",
                ["¡Increíble! Completaste todo 🎉"] = "Amazing! You completed everything 🎉",
                ["¡Gran avance hoy! Sigue así 💪"] = "Great progress today! Keep it up 💪",
                ["{0} completadas, ¡tú puedes! 🚀"] = "{0} completed, you've got this! 🚀",
                ["Sin tareas — ¡agrega tu primera! ✨"] = "No tasks — add your first one! ✨",
                ["{0} tarea(s) esperando tu atención"] = "{0} task(s) waiting for your attention",
                ["Todas"] = "All",
                ["Trabajo"] = "Work",
                ["Salud"] = "Health",
                ["Estudio"] = "Study",
                ["Personal"] = "Personal",
                ["Otros"] = "Other",
                ["Alta"] = "High",
                ["Media"] = "Medium",
                ["Baja"] = "Low",
                ["Nueva tarea"] = "New task",
                ["Tarea \"{0}\" creada"] = "Task \"{0}\" created",
                ["¡Completaste \"{0}\"! 🎉"] = "You completed \"{0}\"! 🎉",
                ["Reabriste \"{0}\""] = "You reopened \"{0}\"",
                ["Progreso"] = "Progress",
                ["Tarea reabierta"] = "Task reopened",
                ["Cambios guardados en \"{0}\""] = "Changes saved to \"{0}\"",
                ["Tarea actualizada"] = "Task updated",
                ["¿Eliminar \"{0}\"?"] = "Delete \"{0}\"?",
                ["Tarea \"{0}\" eliminada"] = "Task \"{0}\" deleted",
                ["Eliminada"] = "Deleted",
                ["Prioridad {0}"] = "Priority {0}",
                ["{0} entrada"] = "{0} entry",
                ["{0} entradas"] = "{0} entries",
                ["{0} nota"] = "{0} note",
                ["{0} notas"] = "{0} notes",
                ["{0} palabra"] = "{0} word",
                ["{0} palabras"] = "{0} words",
                ["Método:"] = "Method:",
                ["Pila de llamadas:"] = "Call stack:",
                ["DoItNow - Error Detectado"] = "DoItNow - Error Detected",
                ["Conexión"] = "Connection",
                ["Otro"] = "Other",
                ["Texto plano"] = "Plain text",
                ["tarea"] = "task",
                ["tareas"] = "tasks",
                ["pendiente"] = "pending",
                ["pendientes"] = "pending",
                ["¿Cómo puedo estructurar mis tareas de hoy para ser más eficiente?"] =
                    "How can I structure today's tasks to be more efficient?",
                ["Revisa las prioridades recomendadas para mis pendientes."] =
                    "Review the recommended priorities for my pending items.",
                ["Dame un consejo rápido de productividad técnica."] =
                    "Give me a quick technical productivity tip.",

                // ── Validación de perfiles ─────────────────────────────────
                ["El nombre del perfil debe tener al menos 2 caracteres."] =
                    "The profile name must be at least 2 characters long.",
                ["El nombre no puede superar {0} caracteres."] =
                    "The name cannot exceed {0} characters.",
                ["Ya existe un perfil con ese nombre."] =
                    "A profile with that name already exists.",
                ["El perfil ya no existe."] = "The profile no longer exists.",

                // ── Conversión de documentos ───────────────────────────────
                ["Documentos (*.pdf;*.docx;*.xlsx;*.csv;*.tsv;*.json;*.md;*.txt)|*.pdf;*.docx;*.xlsx;*.csv;*.tsv;*.json;*.md;*.txt|" +
                 "PDF (*.pdf)|*.pdf|" +
                 "Word (*.docx)|*.docx|" +
                 "Excel (*.xlsx)|*.xlsx|" +
                 "CSV (*.csv;*.tsv)|*.csv;*.tsv|" +
                 "JSON (*.json)|*.json|" +
                 "Markdown y texto (*.md;*.txt)|*.md;*.txt|" +
                 "Todos los archivos (*.*)|*.*"] =
                    "Documents (*.pdf;*.docx;*.xlsx;*.csv;*.tsv;*.json;*.md;*.txt)|*.pdf;*.docx;*.xlsx;*.csv;*.tsv;*.json;*.md;*.txt|" +
                    "PDF (*.pdf)|*.pdf|" +
                    "Word (*.docx)|*.docx|" +
                    "Excel (*.xlsx)|*.xlsx|" +
                    "CSV (*.csv;*.tsv)|*.csv;*.tsv|" +
                    "JSON (*.json)|*.json|" +
                    "Markdown and text (*.md;*.txt)|*.md;*.txt|" +
                    "All files (*.*)|*.*",
                ["Texto"] = "Text",
                ["Markdown"] = "Markdown",
                ["CSV"] = "CSV",
                ["JSON"] = "JSON",
                ["HTML"] = "HTML",
                ["Excel"] = "Excel",
                ["Word"] = "Word",
                ["Texto (.txt)"] = "Text (.txt)",
                ["Desconocido"] = "Unknown",
                ["En cola"] = "Queued",
                ["Listo · {0}"] = "Done · {0}",
                ["No se pudo leer el archivo: {0}"] = "Could not read the file: {0}",
                ["El PDF no tiene texto seleccionable. Si es un escaneo, necesita OCR y todavía no está soportado."] =
                    "The PDF has no selectable text. If it is a scan, it needs OCR and is not supported yet.",
                ["El archivo no contiene texto que se pueda convertir."] =
                    "The file contains no text that can be converted.",
                ["El archivo no contiene filas que se puedan convertir."] =
                    "The file contains no rows that can be converted.",
                ["Excel (.xlsx)"] = "Excel (.xlsx)",
                ["Word (.docx)"] = "Word (.docx)",
                ["La conversión {0} → {1} no está disponible."] =
                    "The conversion {0} → {1} is not available.",
                ["Los .doc antiguos no se pueden leer. Ábrelo en Word y guárdalo como .docx."] =
                    "Legacy .doc files cannot be read. Open it in Word and save it as .docx.",
                ["Los .xls antiguos no se pueden leer. Guárdalo como .xlsx."] =
                    "Legacy .xls files cannot be read. Save it as .xlsx.",
                ["PowerPoint todavía no está soportado."] =
                    "PowerPoint is not supported yet.",
                ["HTML está soportado como salida, no como entrada."] =
                    "HTML is supported as output, not as input.",
                ["Formato {0} no soportado."] = "Format {0} is not supported.",

                // ── Inspector y opciones de conversión ─────────────────────
                ["Formato"] = "Format",
                ["Tamaño"] = "Size",
                ["Páginas"] = "Pages",
                ["{0} página"] = "{0} page",
                ["{0} páginas"] = "{0} pages",
                ["Hojas"] = "Sheets",
                ["{0} hoja"] = "{0} sheet",
                ["{0} hojas"] = "{0} sheets",
                ["Tabla"] = "Table",
                ["{0} filas · {1} columnas"] = "{0} rows · {1} columns",
                ["Palabras"] = "Words",
                ["Codificación"] = "Encoding",
                ["Delimitador"] = "Delimiter",
                ["Aviso"] = "Warning",
                ["PDF sin capa de texto: necesita OCR para extraer contenido."] =
                    "PDF without a text layer: OCR is required to extract its content.",
                ["coma (,)"] = "comma (,)",
                ["punto y coma (;)"] = "semicolon (;)",
                ["tabulador"] = "tab",
                ["barra vertical (|)"] = "pipe (|)",
                ["El PDF no tiene páginas."] = "The PDF has no pages.",
                ["Rango no válido: {0}"] = "Invalid range: {0}",
                ["El rango {0} supera las {1} páginas."] = "Range {0} exceeds the {1} pages.",
                ["Indica al menos una página."] = "Select at least one page.",
                ["Rango de páginas no válido."] = "Invalid page range.",
                ["Páginas a convertir"] = "Pages to convert",
                ["Vacío = todas. Ejemplo: 1-3,5"] = "Empty = all. Example: 1-3,5",
                ["Hoja a convertir"] = "Sheet to convert",
                ["Delimitador de entrada"] = "Input delimiter",
                ["Codificación de entrada"] = "Input encoding",
                ["Auto (detectar)"] = "Auto (detect)",
                ["Coma (,)"] = "Comma (,)",
                ["Punto y coma (;)"] = "Semicolon (;)",
                ["Tabulador"] = "Tab",
                ["Barra vertical (|)"] = "Pipe (|)",
                ["UTF-8"] = "UTF-8",
                ["UTF-16 LE"] = "UTF-16 LE",
                ["Windows-1252"] = "Windows-1252",

                // ── Bóveda ─────────────────────────────────────────────────
                ["La bóveda ya tiene una contraseña maestra."] =
                    "The vault already has a master password.",
                ["La bóveda no está desbloqueada."] = "The vault is not unlocked.",
                ["La bóveda no tiene contraseña maestra."] =
                    "The vault has no master password.",
                ["La bóveda no está desbloqueada con contraseña maestra."] =
                    "The vault is not unlocked with the master password.",
                ["El título es obligatorio."] = "The title is required.",
                ["La entrada ya no existe."] = "The entry no longer exists.",
                ["La entrada no existe."] = "The entry does not exist.",
                ["El archivo supera el límite de {0} MB."] =
                    "The file exceeds the {0} MB limit.",
                ["El archivo adjunto ya no existe."] = "The attachment no longer exists.",
                ["El archivo no es una exportación válida de DoItNow."] =
                    "The file is not a valid DoItNow export.",
                ["Contraseña incorrecta o archivo dañado."] =
                    "Incorrect password or corrupted file.",
                ["La exportación no contiene entradas."] = "The export contains no entries.",
                ["La bóveda está bloqueada. Introduce la contraseña maestra."] =
                    "The vault is locked. Enter the master password.",
                ["Falta la configuración de la bóveda: {0}"] =
                    "Missing vault configuration: {0}",
                ["La contraseña no puede estar vacía."] =
                    "The password cannot be empty.",
                ["Formato de cifrado desconocido."] =
                    "Unknown encryption format.",

                // ── Respaldos ──────────────────────────────────────────────
                ["Sin duración"] = "No duration",
                ["La contraseña del respaldo es obligatoria."] =
                    "The backup password is required.",
                ["La carpeta de respaldo es obligatoria."] =
                    "The backup folder is required.",
                ["No se pudo generar un nombre único para el respaldo."] =
                    "Could not generate a unique backup name.",

                // ── Google Drive ───────────────────────────────────────────
                ["El nombre del respaldo es obligatorio."] =
                    "The backup name is required.",
                ["Google Drive no devolvió la URL de carga del respaldo."] =
                    "Google Drive did not return the backup upload URL.",
                ["Falta el identificador del respaldo."] =
                    "The backup identifier is missing.",
                ["Google Drive rechazó la petición incluso después de renovar el token."] =
                    "Google Drive rejected the request even after renewing the token.",
                ["Google Drive respondió {0} ({1})."] =
                    "Google Drive responded {0} ({1}).",
                ["Falta el Client ID de Google."] = "The Google Client ID is missing.",
                ["La autorización no se completó en 3 minutos. Inténtalo de nuevo."] =
                    "Authorization did not complete within 3 minutes. Try again.",
                ["Google rechazó la solicitud de autorización."] =
                    "Google rejected the authorization request.",
                ["Google devolvió el error '{0}'."] = "Google returned the error '{0}'.",
                ["El parámetro state no coincide; la autorización se canceló por seguridad."] =
                    "The state parameter does not match; authorization was cancelled for security.",
                ["Cuenta conectada"] = "Account connected",
                ["Ya puedes cerrar esta pestaña y volver a DoItNow."] =
                    "You can close this tab and return to DoItNow.",
                ["No se pudo conectar"] = "Could not connect",
                ["Vuelve a DoItNow e inténtalo de nuevo."] =
                    "Return to DoItNow and try again.",
                ["Primero guarda el Client ID y el Client Secret de Google."] =
                    "First save the Google Client ID and Client Secret.",
                ["Google no devolvió un refresh token. Quita el acceso de la app en tu cuenta " +
                 "de Google y vuelve a conectar para forzar el consentimiento."] =
                    "Google did not return a refresh token. Remove the app's access in your Google " +
                    "account and reconnect to force consent.",
                ["Conecta tu cuenta de Google antes de usar los respaldos."] =
                    "Connect your Google account before using backups.",
                ["La sesión de Google no está activa. Vuelve a conectar la cuenta."] =
                    "The Google session is not active. Reconnect the account.",
                ["La sesión de Google expiró o fue revocada. Vuelve a conectar la cuenta."] =
                    "The Google session expired or was revoked. Reconnect the account.",

                // ── Importación de .env ────────────────────────────────────
                ["Importado desde {0} el {1:yyyy-MM-dd}."] =
                    "Imported from {0} on {1:yyyy-MM-dd}.",

                // ── Nombres de temas ───────────────────────────────────────
                ["Claro"] = "Light",
                ["Oscuro"] = "Dark",
                ["Medianoche"] = "Midnight",
                ["Océano"] = "Ocean",
                ["Alto contraste"] = "High contrast",

                // ── Widget de escritorio ─────────────────────────────────
                ["Widget de DoItNow"] = "DoItNow widget",
                ["Widget de escritorio"] = "Desktop widget",
                ["Un panel compacto con tus pendientes, el progreso de hoy y añadido rápido. Se puede mover, fijar y cambiar entre claro y oscuro."] =
                    "A compact panel with your pending tasks, today's progress and quick add. " +
                    "It can be moved, pinned and switched between light and dark.",
                ["Mostrar widget al iniciar"] = "Show widget on startup",
                ["Abrir ahora"] = "Open now",
                ["Widget abierto"] = "Widget opened",
                ["Cambiar claro/oscuro"] = "Switch light/dark",
                ["Mantener siempre visible"] = "Keep always on top",
                ["Hechas hoy"] = "Done today",
                ["Vence hoy"] = "Due today",
                ["Progreso hoy"] = "Today's progress",
                ["Progreso de hoy"] = "Today's progress",
                ["Sin tareas pendientes"] = "No pending tasks",
                ["Todo al día"] = "All caught up",
                ["{0} de {1}"] = "{0} of {1}",
                ["{0}, {1}"] = "{0}, {1}",
                ["MAÑ"] = "TMRW",
                ["buenos días"] = "good morning",
                ["buenas tardes"] = "good afternoon",
                ["buenas noches"] = "good evening",
                ["Actualizar"] = "Refresh",
                ["Abrir DoItNow"] = "Open DoItNow",

                // ── Guía de configuración de IA ─────────────────────────────
                ["DoItNow — Cómo funciona la IA"] = "DoItNow — How AI works",
                ["Cómo funciona la IA"] = "How AI works",
                ["DoItNow usa Groq Cloud o un modelo local con Ollama. Elige una opción; no necesitas las dos."] =
                    "DoItNow uses Groq Cloud or a local model with Ollama. Pick one option; you don't need both.",
                ["La forma más rápida: crea una clave gratuita de Groq. No instalas nada y el chat funciona en un par de minutos."] =
                    "The fastest way: create a free Groq key. Nothing to install and the chat works in a couple of minutes.",
                ["Opción A · Groq Cloud"] = "Option A · Groq Cloud",
                ["Nube · ideal para empezar"] = "Cloud · best to start",
                ["La respuesta la genera Groq en sus servidores. Necesitas internet y una clave gratuita."] =
                    "Groq generates the answer on its servers. You need internet and a free key.",
                ["Crea una cuenta gratuita en console.groq.com."] =
                    "Create a free account at console.groq.com.",
                ["Entra en API Keys → Create API Key, ponle un nombre y copia la clave (empieza por gsk_). Solo se muestra una vez."] =
                    "Go to API Keys → Create API Key, give it a name and copy the key (it starts with gsk_). It is shown only once.",
                ["En DoItNow abre Configuración → Groq Cloud, pega la clave y pulsa Guardar Configuración."] =
                    "In DoItNow open Settings → Groq Cloud, paste the key and click Save Settings.",
                ["En Modo de operación elige Groq (o Auto), vuelve al Chat y pulsa Reconectar."] =
                    "Under Operating mode choose Groq (or Auto), go back to Chat and click Reconnect.",
                ["¿Dónde se gestiona? En console.groq.com → API Keys puedes crear, rotar o revocar claves. Si revocas la que usa DoItNow, el chat deja de responder hasta que pegues otra."] =
                    "Where do I manage it? At console.groq.com → API Keys you can create, rotate or revoke keys. If you revoke the one DoItNow uses, the chat stops working until you paste another.",
                ["Abrir console.groq.com ↗"] = "Open console.groq.com ↗",
                ["Opción B · Ollama local"] = "Option B · Local Ollama",
                ["Local · privada y sin conexión"] = "Local · private and offline",
                ["El modelo se ejecuta en tu equipo. Tus mensajes no salen de tu PC, pero necesita instalación y varios GB de disco."] =
                    "The model runs on your machine. Your messages never leave your PC, but it needs installation and several GB of disk.",
                ["Descarga e instala Ollama desde ollama.com/download."] =
                    "Download and install Ollama from ollama.com/download.",
                ["Abre una terminal y descarga un modelo:"] = "Open a terminal and download a model:",
                ["Copiar comando"] = "Copy command",
                ["Copiar"] = "Copy",
                ["Si tu equipo es modesto, usa llama3.2:1b."] =
                    "If your machine is modest, use llama3.2:1b.",
                ["Deja Ollama en marcha. Si no está activo, ejecuta:"] =
                    "Keep Ollama running. If it is not active, run:",
                ["En DoItNow abre Configuración → Ollama, pulsa Detectar modelos, elige el modelo y Guardar Configuración."] =
                    "In DoItNow open Settings → Ollama, click Detect models, choose the model and Save Settings.",
                ["En Modo de operación elige Ollama (o Auto), vuelve al Chat y pulsa Reconectar."] =
                    "Under Operating mode choose Ollama (or Auto), go back to Chat and click Reconnect.",
                ["La primera descarga puede tardar varios minutos. La velocidad y la calidad dependen de tu RAM y tu tarjeta gráfica."] =
                    "The first download can take several minutes. Speed and quality depend on your RAM and graphics card.",
                ["Descargar Ollama ↗"] = "Download Ollama ↗",
                ["¿Qué modo elijo?"] = "Which mode should I pick?",
                ["Prueba Ollama local; si no está disponible y hay clave, usa Groq."] =
                    "Tries local Ollama first; if unavailable and a key exists, uses Groq.",
                ["Solo local. Si Ollama no está activo, el chat lo avisa."] =
                    "Local only. If Ollama is not running, the chat warns you.",
                ["Solo nube. Si no hay clave, el chat lo avisa."] =
                    "Cloud only. If there is no key, the chat warns you.",
                ["Privacidad"] = "Privacy",
                ["Con Groq, tus mensajes se envían a los servidores de Groq para generar la respuesta."] =
                    "With Groq, your messages are sent to Groq servers to generate the answer.",
                ["Con Ollama, todo se queda en tu equipo."] = "With Ollama, everything stays on your machine.",
                ["La clave de Groq se guarda en la base local de tu perfil y se muestra enmascarada."] =
                    "The Groq key is stored in your profile's local database and shown masked.",
                ["No escribas secretos reales en el chat; para eso está la bóveda cifrada."] =
                    "Don't type real secrets into the chat; use the encrypted vault for that.",
                ["Si el chat no responde"] = "If the chat doesn't respond",
                ["«Ingresa tu API Key»: falta la clave o no pulsaste Guardar Configuración."] =
                    "\"Enter your API Key\": the key is missing or you didn't click Save Settings.",
                ["«Ollama desconectado»: abre Ollama o ejecuta ollama serve."] =
                    "\"Ollama disconnected\": open Ollama or run ollama serve.",
                ["«Error 401/403»: la clave no es válida o fue revocada. Crea otra en console.groq.com."] =
                    "\"Error 401/403\": the key is invalid or was revoked. Create another one at console.groq.com.",
                ["Después de cambiar cualquier ajuste, pulsa Reconectar en el chat."] =
                    "After changing any setting, click Reconnect in the chat.",
                ["Puedes volver a abrir esta guía con el botón ? del chat."] =
                    "You can reopen this guide with the ? button in the chat.",
                ["Abrir Configuración"] = "Open Settings",
                ["Entendido"] = "Got it",
                ["La IA todavía no está conectada"] = "AI is not connected yet",
                ["Conecta Groq Cloud (rápido, gratis) u Ollama en local en un par de minutos."] =
                    "Connect Groq Cloud (fast, free) or local Ollama in a couple of minutes.",
                ["Ver guía"] = "View guide",
                ["Ocultar aviso"] = "Hide notice",
                ["Abrir la guía paso a paso"] = "Open the step-by-step guide",
                ["¿Cómo funciona la IA? Ver guía paso a paso →"] = "How does AI work? See the step-by-step guide →"
            };
    }
}
