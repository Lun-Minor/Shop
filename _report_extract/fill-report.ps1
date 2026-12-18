$ErrorActionPreference = "Stop"
$utf8 = New-Object System.Text.UTF8Encoding $false
function Read-Utf8($path) { [System.IO.File]::ReadAllText($path, $utf8) }

$word = $null
$doc = $null
try {
    $word = New-Object -ComObject Word.Application
    $word.Visible = $false
    $word.DisplayAlerts = 0
    $path = "C:\Users\Lun\Desktop\отчет .docx"
    $doc = $word.Documents.Open($path)

    $wdStory = 6
    $wdAlignLeft = 0
    $wdAlignCenter = 1
    $wdAlignJustify = 3
    $wdLineSpace1pt5 = 1
    $wdLineSpaceSingle = 0
    $wdPageBreak = 7
    $wdCharacter = 1

    function Go-End {
        $word.Selection.EndKey($wdStory) | Out-Null
    }

    function Set-Times14($bold, $align, $firstIndent) {
        $word.Selection.Font.Name = "Times New Roman"
        $word.Selection.Font.Size = 14
        $word.Selection.Font.Bold = $bold
        $word.Selection.Font.Italic = $false
        $word.Selection.Font.Color = 0
        $word.Selection.ParagraphFormat.Alignment = $align
        $word.Selection.ParagraphFormat.FirstLineIndent = $firstIndent
        $word.Selection.ParagraphFormat.LeftIndent = 0
        $word.Selection.ParagraphFormat.RightIndent = 0
        $word.Selection.ParagraphFormat.SpaceBefore = 0
        $word.Selection.ParagraphFormat.SpaceAfter = 0
        $word.Selection.ParagraphFormat.LineSpacingRule = $wdLineSpace1pt5
    }

    function Add-Heading($text) {
        Go-End
        $word.Selection.Style = $doc.Styles.Item("Заголовок 1")
        Set-Times14 $true $wdAlignCenter 0
        $word.Selection.TypeText($text)
    }

    function Add-Body($text) {
        Go-End
        $word.Selection.TypeParagraph()
        $word.Selection.Style = $doc.Styles.Item("Обычный")
        Set-Times14 $false $wdAlignJustify 35.45
        $word.Selection.TypeText($text)
    }

    function Add-LeftCaption($text) {
        Go-End
        $word.Selection.TypeParagraph()
        $word.Selection.Style = $doc.Styles.Item("Обычный")
        Set-Times14 $false $wdAlignLeft 0
        $word.Selection.TypeText($text)
    }

    function Add-Center($text) {
        Go-End
        $word.Selection.TypeParagraph()
        $word.Selection.Style = $doc.Styles.Item("Обычный")
        Set-Times14 $false $wdAlignCenter 0
        $word.Selection.TypeText($text)
    }

    function Add-Code($text) {
        Go-End
        $word.Selection.TypeParagraph()
        $range = $word.Selection.Range
        $table = $doc.Tables.Add($range, 1, 1)
        $table.PreferredWidthType = 2
        $table.PreferredWidth = 100
        foreach ($edge in 1..4) {
            $border = $table.Borders.Item($edge)
            $border.LineStyle = 1
            $border.LineWidth = 4
            $border.Color = 0
        }
        $cell = $table.Cell(1, 1).Range
        $cell.MoveEnd($wdCharacter, -1) | Out-Null
        $cell.Text = $text.TrimEnd()
        $cell.Font.Name = "Courier New"
        $cell.Font.Size = 10
        $cell.Font.Bold = $false
        $cell.ParagraphFormat.Alignment = $wdAlignLeft
        $cell.ParagraphFormat.FirstLineIndent = 0
        $cell.ParagraphFormat.LineSpacingRule = $wdLineSpaceSingle
        $cell.ParagraphFormat.SpaceBefore = 0
        $cell.ParagraphFormat.SpaceAfter = 0
        Go-End
    }

    Add-Heading "ОТЧЕТ О ВЫПОЛНЕНИИ ЗАДАНИЯ 6"
    Add-Body "Цель работы: разработать библиотеку классов для расчёта объёма закупки товаров и подключить её к приложению магазина обуви."
    Add-Body "Для отдела закупок и логистики подготовлена отдельная библиотека WSUniversalLib. Решение размещено на рабочем столе: файл WSUniversalLib.sln и проект библиотеки классов с тем же именем. Результат сборки – файл WSUniversalLib.dll. Класс и метод объявлены с модификатором public, чтобы внешнее приложение могло к ним обратиться."
    Add-Body "В библиотеке один класс Calculation. Метод GetQuantityForOrder принимает идентификатор категории, идентификатор поставщика, количество товара, цену и скидку и возвращает целое число условных единиц закупки. Базовый объём равен количеству, умноженному на цену с учётом скидки и на коэффициент категории. Для категории 1 коэффициент равен 2,3, для категории 2 – 4,5. Затем объём увеличивается на страховой запас поставщика: у поставщика 1 потери составляют 0,1 %, у поставщика 2 – 0,5 %. Значение делится на (1 − доля потерь) и округляется до ближайшего большего целого."
    Add-Body "Если категория или поставщик отсутствуют в перечне, количество или цена меньше либо равны нулю, а скидка меньше нуля или больше единицы, метод возвращает −1. Скидка передаётся долей: значение 0,10 означает 10 %. Код метода приведён в листинге 14."
    Add-LeftCaption "Листинг 14 – Код класса Calculation"
    Add-Code (Read-Utf8 "C:\Users\Lun\Desktop\Shop\_report_extract\listing14.cs")
    Add-Body "Библиотека подключена к проекту Shop ссылкой на проект WSUniversalLib. При сборке магазина библиотека собирается вместе с ним, а файл dll копируется рядом с программой. В карточке заказа для каждой позиции вызывается GetQuantityForOrder. Категория и поставщик берутся из товара, количество – из строки заказа, цена – из поля Price. Скидка в базе хранится в процентах, поэтому перед вызовом значение Sale делится на 100. Если расчёт невозможен, в карточке пишется «объем закупки не рассчитан», иначе выводится полученное число. Фрагмент вызова приведён в листинге 15."
    Add-LeftCaption "Листинг 15 – Вызов расчёта из карточки заказа"
    Add-Code (Read-Utf8 "C:\Users\Lun\Desktop\Shop\_report_extract\listing15.cs")
    Add-Body "Контрольный пример: 15 единиц товара категории 1 по цене 200 со скидкой 10 % у поставщика 1. Базовый объём равен 15 × (200 × (1 − 0,10)) × 2,3 = 6210. С учётом потерь 0,1 % получается 6210 / (1 − 0,001) ≈ 6216,22. После округления вверх результат равен 6217. Для несуществующей категории 3, нулевого количества и скидки больше единицы метод возвращает −1."
    Add-Body "Проект библиотеки показан на рисунке 44. Результат расчёта в списке заказов магазина – на рисунке 45."
    Add-Center "здесь вставь скриншот"
    Add-Center "Рисунок 44 – Проект библиотеки WSUniversalLib"
    Add-Center "здесь вставь скриншот"
    Add-Center "Рисунок 45 – Объём закупки в списке заказов"

    if ($doc.TablesOfContents.Count -ge 1) {
        $doc.TablesOfContents.Item(1).Update()
    }

    $doc.Save()
    Write-Host "SAVED"
}
finally {
    if ($doc -ne $null) { $doc.Close() }
    if ($word -ne $null) { $word.Quit() }
    [System.GC]::Collect()
    [System.GC]::WaitForPendingFinalizers()
}
