package com.example.DOAN.JAVA.controller;

import com.example.DOAN.JAVA.model.User;
import com.example.DOAN.JAVA.service.TransactionService;
import com.example.DOAN.JAVA.service.UserService;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.GetMapping;

import java.security.Principal;
import java.text.NumberFormat;
import java.util.Locale;
import java.util.Map;

@Controller
@RequiredArgsConstructor
public class HomeController {

    private final UserService userService;
    private final TransactionService transactionService;

    @GetMapping("/")
    public String home(Principal principal, Model model) {
        if (principal == null) {
            return "redirect:/login";
        }

        User user = userService.findByEmail(principal.getName());

        int income = transactionService.getIncome(user);
        int expense = transactionService.getExpense(user);
        int balance = transactionService.getBalance(user);
        Map<String, Integer> monthlyData = transactionService.getMonthlySummary(user);

        // Định dạng tiền theo chuẩn Việt Nam
        NumberFormat formatter = NumberFormat.getInstance(new Locale("vi", "VN"));
        String incomeFormatted = formatter.format(income);
        String expenseFormatted = formatter.format(expense);
        String balanceFormatted = formatter.format(balance);

        model.addAttribute("income", income);                         // dùng cho biểu đồ JS
        model.addAttribute("expense", expense);
        model.addAttribute("balance", balance);
        model.addAttribute("monthlyData", monthlyData);

        model.addAttribute("incomeFormatted", incomeFormatted);       // dùng trong view HTML
        model.addAttribute("expenseFormatted", expenseFormatted);
        model.addAttribute("balanceFormatted", balanceFormatted);

        return "home";
    }

}
