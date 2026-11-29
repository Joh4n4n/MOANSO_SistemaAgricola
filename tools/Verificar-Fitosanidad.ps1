param(
    [ValidateRange(1, 15)][int]$Hasta = 15,
    [ValidateSet('Debug', 'Release')][string]$Configuracion = 'Debug',
    [string]$Capturas = '',
    [switch]$Navegacion
)

# Ejecutar con Windows PowerShell 5.1 -STA, que utiliza .NET Framework.
# No consulta servicios ni guarda registros. Las capturas son opcionales.
$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$proyecto = Join-Path $raiz 'MOANSO_SistemaAgricola'
$especificacion = Get-Content (Join-Path $raiz 'docs/UI/ESPECIFICACION_PANTALLAS.md') -Raw -Encoding UTF8
$secciones = [regex]::Split($especificacion, '(?m)^### \d+\. ')[1..15]
[xml]$csproj = Get-Content (Join-Path $proyecto 'MOANSO_SistemaAgricola.csproj') -Raw -Encoding UTF8
$ns = New-Object System.Xml.XmlNamespaceManager($csproj.NameTable)
$ns.AddNamespace('m', 'http://schemas.microsoft.com/developer/msbuild/2003')

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
[System.Windows.Forms.Application]::EnableVisualStyles()
[System.Windows.Forms.Application]::SetCompatibleTextRenderingDefault($false)
$ensamblado = [System.Reflection.Assembly]::LoadFrom((Join-Path $proyecto "bin/$Configuracion/MOANSO_SistemaAgricola.exe"))

function Comprobar([bool]$condicion, [string]$mensaje) {
    if (-not $condicion) { throw $mensaje }
}

function Controles($contenedor) {
    foreach ($control in $contenedor.Controls) {
        $control
        Controles $control
    }
}

function ComprobarLimites($formulario) {
    foreach ($control in $formulario.Controls) {
        Comprobar ($control.Left -ge 0 -and $control.Top -ge 0 -and
            $control.Right -le $formulario.ClientSize.Width -and
            $control.Bottom -le $formulario.ClientSize.Height) "Control fuera de ventana: $($formulario.Name)/$($control.Name)"
        if ($control -is [System.Windows.Forms.GroupBox]) {
            foreach ($hijo in $control.Controls) {
                Comprobar ($hijo.Left -ge 0 -and $hijo.Top -ge 0 -and
                    $hijo.Right -le $control.ClientSize.Width -and
                    $hijo.Bottom -le $control.ClientSize.Height) "Campo fuera de grupo: $($formulario.Name)/$($hijo.Name)"
            }
        }
    }
    $tabla = $formulario.Controls | Where-Object { $_ -is [System.Windows.Forms.DataGridView] }
    $grupo = $formulario.Controls | Where-Object { $_ -is [System.Windows.Forms.GroupBox] }
    Comprobar (-not $tabla.Bounds.IntersectsWith($grupo.Bounds)) "Tabla y grupo se superponen: $($formulario.Name)"
    foreach ($boton in ($formulario.Controls | Where-Object { $_ -is [System.Windows.Forms.Button] })) {
        Comprobar (-not $tabla.Bounds.IntersectsWith($boton.Bounds) -and -not $grupo.Bounds.IntersectsWith($boton.Bounds)) "Botón superpuesto al contenido: $($formulario.Name)/$($boton.Name)"
    }
}

function ComprobarApertura($accion, [string]$tipoEsperado) {
    $script:tipoEsperado = $tipoEsperado
    $script:tipoObservado = ''
    $script:formulariosPrevios = @([System.Windows.Forms.Application]::OpenForms | ForEach-Object { $_ })
    $temporizador = New-Object System.Windows.Forms.Timer
    $temporizador.Interval = 100
    $temporizador.Add_Tick({
        foreach ($abierto in @([System.Windows.Forms.Application]::OpenForms | ForEach-Object { $_ })) {
            if ($script:formulariosPrevios -notcontains $abierto) {
                $script:tipoObservado = $abierto.GetType().Name
                $abierto.Close()
            }
        }
    })
    try {
        $temporizador.Start()
        & $accion
    } finally { $temporizador.Stop(); $temporizador.Dispose() }
    Comprobar ($script:tipoObservado -eq $tipoEsperado) "Navegación incorrecta: se esperaba $tipoEsperado y abrió $script:tipoObservado"
}

if ($Capturas) { New-Item -ItemType Directory -Path $Capturas -Force | Out-Null }
$eventos = [System.ComponentModel.Component].GetProperty('Events', [System.Reflection.BindingFlags]'NonPublic,Instance')
$claveClick = [System.Windows.Forms.Control].GetField('EventClick', [System.Reflection.BindingFlags]'NonPublic,Static').GetValue($null)
$resumen = @()

for ($indice = 0; $indice -lt $Hasta; $indice++) {
    $filas = @()
    foreach ($linea in ($secciones[$indice] -split '\r?\n')) {
        if ($linea -match '^\| ([^|]+) \| `([^`]+)` \| ([^|]+) \| (.*) \|$') {
            $filas += [pscustomobject]@{ Tipo = $Matches[1].Trim(); Nombre = $Matches[2]; Texto = $Matches[3].Trim() }
        }
    }
    $definicion = $filas | Where-Object Tipo -eq 'Form'
    $nombre = $definicion.Nombre
    foreach ($archivo in @("$nombre.cs", "$nombre.Designer.cs", "$nombre.resx")) {
        Comprobar (Test-Path (Join-Path $proyecto "FitosanidadForms/$archivo")) "Falta $archivo"
        $atributo = if ($archivo.EndsWith('.resx')) { 'EmbeddedResource' } else { 'Compile' }
        Comprobar ($csproj.SelectNodes("//m:$atributo[@Include='FitosanidadForms\$archivo']", $ns).Count -eq 1) "Inclusión incorrecta o duplicada de $archivo"
    }
    [xml]$recurso = Get-Content (Join-Path $proyecto "FitosanidadForms/$nombre.resx") -Raw -Encoding UTF8
    $formulario = [Activator]::CreateInstance($ensamblado.GetType("MOANSO_SistemaAgricola.$nombre", $true))
    try {
        Comprobar ($formulario.Text -eq ($definicion.Texto + ' - Sistema Fitosanitario')) "Título incorrecto: $nombre"
        $todos = @(Controles $formulario)
        $nombres = @($todos | Where-Object Name | ForEach-Object Name)
        Comprobar (($nombres | Select-Object -Unique).Count -eq $nombres.Count) "Names repetidos: $nombre"
        foreach ($fila in ($filas | Where-Object Tipo -ne 'Form')) {
            $encontrados = $formulario.Controls.Find($fila.Nombre, $true)
            Comprobar ($encontrados.Count -eq 1) "Control ausente o duplicado: $nombre/$($fila.Nombre)"
            $control = $encontrados[0]
            $tipo = ($fila.Tipo -split ' ')[0]
            Comprobar ($control.GetType().Name -eq $tipo) "Tipo incorrecto: $nombre/$($fila.Nombre)"
            if ($fila.Tipo -like '*ReadOnly*') { Comprobar $control.ReadOnly "Campo editable de consulta: $nombre/$($fila.Nombre)" }
            if ($fila.Tipo -like '*Multiline*') { Comprobar $control.Multiline "Falta Multiline: $nombre/$($fila.Nombre)" }
            if ($tipo -eq 'ComboBox') {
                Comprobar ($control.DropDownStyle -eq 'DropDownList') "Combo editable: $nombre/$($fila.Nombre)"
                $esperado = if ($fila.Nombre -in @('cboHayIncidencia', 'cboAdecuado', 'cboRecuperada')) { 2 } else { 0 }
                Comprobar ($control.Items.Count -eq $esperado) "Catálogo no documentado: $nombre/$($fila.Nombre)"
                if ($esperado) {
                    Comprobar ($control.Items[0] -eq 'Sí' -and $control.Items[1] -eq 'No') "Opciones incorrectas: $nombre/$($fila.Nombre)"
                }
            }
            if ($tipo -eq 'DataGridView') {
                $columnas = ($fila.Texto -replace '^Columnas: ', '') -split '; '
                Comprobar ($control.Columns.Count -eq $columnas.Count) "Número de columnas incorrecto: $nombre"
                for ($c = 0; $c -lt $columnas.Count; $c++) {
                    Comprobar ($control.Columns[$c].HeaderText -eq $columnas[$c]) "Encabezado incorrecto: $nombre/$c"
                }
                Comprobar ($control.ReadOnly -and $control.SelectionMode -eq 'FullRowSelect') "Tabla editable o selección incorrecta: $nombre"
                Comprobar (-not $control.AllowUserToAddRows -and -not $control.AllowUserToDeleteRows) "Tabla permite alterar filas: $nombre"
                Comprobar ($control.Rows.Count -eq 0) "Hay registros precargados: $nombre"
            }
            if ($tipo -eq 'Button') {
                Comprobar ($control.Text -eq $fila.Texto) "Texto de botón incorrecto: $nombre/$($fila.Nombre)"
                $click = $eventos.GetValue($control, $null)[$claveClick]
                Comprobar ($null -ne $click) "Falta evento Click: $nombre/$($fila.Nombre)"
                if (-not $control.Enabled) {
                    $toolTip = $formulario.GetType().GetField('toolTipAcciones', [System.Reflection.BindingFlags]'NonPublic,Instance').GetValue($formulario)
                    Comprobar (-not [string]::IsNullOrWhiteSpace($toolTip.GetToolTip($control))) "Botón deshabilitado sin motivo: $nombre/$($fila.Nombre)"
                }
            }
        }
        foreach ($comun in @('lblTituloListado', 'lblReferencia', 'lblSinRegistros')) {
            Comprobar ($formulario.Controls.Find($comun, $true).Count -eq 1) "Falta control común: $nombre/$comun"
        }
        # Cancelar debe limpiar solo campos editables y conservar el contexto de consulta.
        $cancelar = $formulario.Controls.Find('btnCancelar', $true)
        if ($cancelar.Count) {
            $originales = @{}
            foreach ($texto in ($todos | Where-Object { $_ -is [System.Windows.Forms.TextBox] })) {
                $originales[$texto.Name] = $texto.Text
                $texto.Text = 'PRUEBA TEMPORAL'
            }
            foreach ($selector in ($todos | Where-Object { $_ -is [System.Windows.Forms.ComboBox] -and $_.Items.Count -gt 0 })) {
                $selector.SelectedIndex = 0
            }
            foreach ($fechaEditable in ($todos | Where-Object { $_ -is [System.Windows.Forms.DateTimePicker] })) {
                $fechaEditable.Checked = $true
            }
            $click = $eventos.GetValue($cancelar[0], $null)[$claveClick]
            $click.DynamicInvoke($cancelar[0], [EventArgs]::Empty) | Out-Null
            foreach ($texto in ($todos | Where-Object { $_ -is [System.Windows.Forms.TextBox] })) {
                $esperado = if ($texto.ReadOnly) { 'PRUEBA TEMPORAL' } else { '' }
                Comprobar ($texto.Text -eq $esperado) "Cancelar altera contexto o conserva captura: $nombre/$($texto.Name)"
                $texto.Text = $originales[$texto.Name]
            }
            foreach ($selector in ($todos | Where-Object { $_ -is [System.Windows.Forms.ComboBox] })) {
                Comprobar ($selector.SelectedIndex -eq -1) "Cancelar conserva una selección editable: $nombre/$($selector.Name)"
            }
            foreach ($fechaEditable in ($todos | Where-Object { $_ -is [System.Windows.Forms.DateTimePicker] })) {
                Comprobar (-not $fechaEditable.Checked) "Cancelar conserva la fecha seleccionada: $nombre"
            }
        }
        if ($nombre -eq 'FrmRevisionTratamiento') {
            $adecuado = $formulario.Controls.Find('cboAdecuado', $true)[0]
            $ajustes = $formulario.Controls.Find('btnSolicitarAjustes', $true)[0]
            $aprobar = $formulario.Controls.Find('btnAprobarTratamiento', $true)[0]
            $adecuado.SelectedIndex = 0
            Comprobar (-not $ajustes.Enabled -and -not $aprobar.Enabled) 'Se habilitó una decisión sin datos al elegir Sí'
            $adecuado.SelectedIndex = 1
            Comprobar ($ajustes.Enabled -and -not $aprobar.Enabled) 'No se habilitó solo la navegación a ajustes al elegir No'
            $adecuado.SelectedIndex = -1
            Comprobar (-not $ajustes.Enabled) 'Ajustes permanece habilitado sin decisión'
        }
        if ($nombre -eq 'FrmRegistroAplicacion') {
            $fecha = $formulario.Controls.Find('dtpFechaAplicacion', $true)[0]
            Comprobar ($fecha.ShowCheckBox -and -not $fecha.Checked -and $fecha.CustomFormat -eq 'dd/MM/yyyy') 'Fecha inicial marcada o formato incorrecto'
        }
        $formulario.PerformLayout()
        ComprobarLimites $formulario
        $tamanoOriginal = $formulario.Size
        foreach ($tamano in @($formulario.MinimumSize, (New-Object System.Drawing.Size(1400, 850)))) {
            $formulario.Size = $tamano
            $formulario.PerformLayout()
            ComprobarLimites $formulario
        }
        $formulario.Size = $tamanoOriginal
        if ($Capturas) {
            $formulario.ShowInTaskbar = $false
            $formulario.Show()
            [System.Windows.Forms.Application]::DoEvents()
            $bitmap = New-Object System.Drawing.Bitmap($formulario.Width, $formulario.Height)
            try {
                $formulario.DrawToBitmap($bitmap, (New-Object System.Drawing.Rectangle(0, 0, $formulario.Width, $formulario.Height)))
                $bitmap.Save((Join-Path $Capturas ('Pantalla_{0:D2}.png' -f ($indice + 1))), [System.Drawing.Imaging.ImageFormat]::Png)
            } finally { $bitmap.Dispose(); $formulario.Hide() }
        }
        $resumen += [pscustomobject]@{ Pantalla = $indice + 1; Formulario = $nombre; Controles = $nombres.Count; Resultado = 'OK' }
    } finally { $formulario.Dispose() }
}
$resumen | Format-Table -AutoSize
Write-Output "Verificadas $Hasta pantallas: inventario, columnas, consulta, eventos, catálogos, cancelación, decisiones y redimensionamiento."

if ($Navegacion) {
    Comprobar ($Hasta -eq 15) 'La prueba de navegación necesita las 15 pantallas compiladas'
    $principal = [Activator]::CreateInstance($ensamblado.GetType('MOANSO_SistemaAgricola.Form1', $true))
    try {
        $principal.ShowInTaskbar = $false
        $principal.Show()
        Comprobar ($principal.Menu.MenuItems[0].Text -eq 'Fitosanidad') 'Falta menú de Fitosanidad'
        $actores = $principal.Menu.MenuItems[0].MenuItems
        Comprobar ($actores.Count -eq 4) 'Número incorrecto de actores'
        $indiceMenu = 0
        foreach ($actor in $actores) {
            foreach ($entrada in $actor.MenuItems) {
                $tipo = ([regex]::Match($secciones[$indiceMenu], '\| Form \| `([^`]+)`')).Groups[1].Value
                ComprobarApertura { $entrada.PerformClick() } $tipo
                $indiceMenu++
            }
        }
        Comprobar ($indiceMenu -eq 15) 'Faltan pantallas en el menú'
        foreach ($caso in @(
            @('FrmConsultaModulos', 'btnVerFicha', 'FrmFichaModulo'),
            @('FrmFichaModulo', 'btnRegistrarObservaciones', 'FrmRegistroEstadoMuestras'),
            @('FrmTratamientosPendientes', 'btnRevisarPropuesta', 'FrmRevisionTratamiento'),
            @('FrmRevisionTratamiento', 'btnSolicitarAjustes', 'FrmSolicitudCorreccion')
        )) {
            $origen = [Activator]::CreateInstance($ensamblado.GetType("MOANSO_SistemaAgricola.$($caso[0])", $true))
            try {
                $origen.ShowInTaskbar = $false
                $origen.Show()
                if ($caso[0] -eq 'FrmRevisionTratamiento') { $origen.Controls.Find('cboAdecuado', $true)[0].SelectedIndex = 1 }
                $boton = $origen.Controls.Find($caso[1], $true)[0]
                ComprobarApertura { $boton.PerformClick() } $caso[2]
            } finally { $origen.Close(); $origen.Dispose() }
        }
        foreach ($nombrePrevio in @('SeguiDesviaciones', 'SeguiEvaluacion', 'SeguiModuloMantenedor', 'SeguiPlantaMantenedor', 'SeguiProgramacion')) {
            $previo = [Activator]::CreateInstance($ensamblado.GetType("MOANSO_SistemaAgricola.Sub_SeguimientoForms.$nombrePrevio", $true))
            $previo.Dispose()
        }
        Write-Output 'Navegación OK: 15 entradas de menú, 4 enlaces entre pantallas y 5 formularios previos instanciados.'
    } finally { $principal.Close(); $principal.Dispose() }
}
