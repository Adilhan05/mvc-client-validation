/// <reference path="../jquery.validate-vsdoc.js" />
/// <reference path="../jquery.validate.unobtrusive.js" />

jQuery.validator.addMethod("positivenumber", function (value, element) {
    // Если поле пустое, не наша забота (пропускаем)
    if (this.optional(element)) return true; 
    
    // Преобразуем в число и проверяем больше ли оно нуля
    return parseFloat(value) > 0;
});

// Так как параметров нет, используем addBool
jQuery.validator.unobtrusive.adapters.addBool("positivenumber");
