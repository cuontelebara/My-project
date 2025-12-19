package com.example.DOAN.JAVA.controller;

import com.example.DOAN.JAVA.model.Transaction;
import com.example.DOAN.JAVA.model.User;
import com.example.DOAN.JAVA.service.TransactionService;
import com.example.DOAN.JAVA.service.UserService;
import jakarta.validation.Valid;
import lombok.RequiredArgsConstructor;
import org.apache.commons.csv.CSVFormat;
import org.apache.commons.csv.CSVParser;
import org.apache.commons.csv.CSVRecord;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.validation.BindingResult;
import org.springframework.web.bind.annotation.*;
import org.springframework.data.domain.Page;
import org.springframework.data.domain.Pageable;
import org.springframework.data.domain.PageRequest;
import jakarta.servlet.http.HttpServletResponse;
import org.springframework.web.multipart.MultipartFile;

import java.io.*;
import java.nio.charset.StandardCharsets;
import java.security.Principal;
import java.time.LocalDate;
import java.time.format.DateTimeFormatter;
import java.util.*;

@Controller
@RequiredArgsConstructor
@RequestMapping("/transactions")
public class TransactionController {

    private final TransactionService transactionService;
    private final UserService userService;

    private static final DateTimeFormatter DATE_FORMAT = DateTimeFormatter.ofPattern("yyyy-MM-dd");

    @GetMapping
    public String listTransactions(@RequestParam(required = false) String type,
                                   @RequestParam(required = false) Integer month,
                                   @RequestParam(defaultValue = "0") int page,
                                   @RequestParam(defaultValue = "10") int size,
                                   Principal principal,
                                   Model model) {
        if (principal == null) return "redirect:/login";
        User user = userService.findByEmail(principal.getName());
        Pageable pageable = PageRequest.of(page, size);

        Page<Transaction> transactionPage = transactionService.filterByUserTypeMonth(user, type, month, pageable);

        model.addAttribute("transactions", transactionPage.getContent());
        model.addAttribute("page", transactionPage);
        model.addAttribute("income", transactionService.getIncome(user));
        model.addAttribute("expense", transactionService.getExpense(user));
        model.addAttribute("balance", transactionService.getBalance(user));
        model.addAttribute("selectedType", type);
        model.addAttribute("selectedMonth", month);


        return "transaction-list";
    }

    @GetMapping("/add")
    public String showAddForm(Principal principal, Model model) {
        if (principal == null) return "redirect:/login";
        model.addAttribute("transaction", new Transaction());
        return "transaction-form";
    }

    @PostMapping("/add")
    public String save(@ModelAttribute @Valid Transaction transaction,
                       BindingResult result,
                       Principal principal) {
        if (result.hasErrors()) return "transaction-form";

        User user = userService.findByEmail(principal.getName());
        transaction.setUser(user);
        if (transaction.getDate() == null) transaction.setDate(LocalDate.now());

        transactionService.save(transaction);
        return "redirect:/transactions";
    }

    @GetMapping("/edit/{id}")
    public String showEditForm(@PathVariable Long id, Principal principal, Model model) {
        User user = userService.findByEmail(principal.getName());
        Transaction t = transactionService.findByIdAndUser(id, user);
        if (t == null) return "redirect:/transactions";
        model.addAttribute("transaction", t);
        return "transaction-form";
    }

    @PostMapping("/edit/{id}")
    public String update(@PathVariable Long id,
                         @ModelAttribute Transaction transaction,
                         Principal principal) {
        User user = userService.findByEmail(principal.getName());
        transactionService.updateById(id, user, transaction);
        return "redirect:/transactions";
    }

    @GetMapping("/delete/{id}")
    public String delete(@PathVariable Long id, Principal principal) {
        User user = userService.findByEmail(principal.getName());
        transactionService.deleteByIdAndUser(id, user);
        return "redirect:/transactions";
    }

    @GetMapping("/export")
    public void exportCsv(HttpServletResponse response, Principal principal) throws IOException {
        User user = userService.findByEmail(principal.getName());
        List<Transaction> transactions = transactionService.findByUser(user);

        response.setContentType("text/csv");
        response.setHeader("Content-Disposition", "attachment; filename=giao_dich.csv");

        PrintWriter writer = response.getWriter();
        writer.println("description,amount,type,date");

        for (Transaction t : transactions) {
            writer.printf("%s,%d,%s,%s%n",
                    t.getDescription(), t.getAmount(), t.getType(), t.getDate().toString());
        }

        writer.flush();
        writer.close();
    }

    @GetMapping("/import")
    public String showImportForm() {
        return "import-form";
    }

    @PostMapping("/import")
    public String importTransactions(@RequestParam("file") MultipartFile file,
                                     Principal principal,
                                     Model model) {
        if (file.isEmpty()) {
            model.addAttribute("error", "⚠️ Vui lòng chọn file CSV để nhập.");
            return "import-form";
        }

        User user = userService.findByEmail(principal.getName());
        List<String> errorList = new ArrayList<>();
        int successCount = 0;
        int lineNumber = 1;

        try (BufferedReader reader = new BufferedReader(new InputStreamReader(file.getInputStream(), StandardCharsets.UTF_8));
             CSVParser parser = CSVFormat.DEFAULT
                     .withFirstRecordAsHeader()
                     .withIgnoreEmptyLines()
                     .withTrim()
                     .parse(reader)) {

            for (CSVRecord record : parser) {
                lineNumber++;
                try {
                    String description = record.get("description").trim();
                    String amountStr = record.get("amount").trim();
                    String type = record.get("type").trim().toUpperCase();
                    String dateStr = record.get("date").trim();

                    if (description.isEmpty() || amountStr.isEmpty() || type.isEmpty() || dateStr.isEmpty()) {
                        errorList.add("❌ Dòng " + lineNumber + ": Thiếu dữ liệu.");
                        continue;
                    }

                    int amount;
                    try {
                        amount = Integer.parseInt(amountStr);
                    } catch (NumberFormatException e) {
                        errorList.add("❌ Dòng " + lineNumber + ": Số tiền không hợp lệ (" + amountStr + ").");
                        continue;
                    }

                    if (!type.equals("INCOME") && !type.equals("EXPENSE")) {
                        errorList.add("❌ Dòng " + lineNumber + ": Loại không hợp lệ (" + type + ").");
                        continue;
                    }

                    LocalDate date;
                    try {
                        date = LocalDate.parse(dateStr, DATE_FORMAT);
                    } catch (Exception e) {
                        errorList.add("❌ Dòng " + lineNumber + ": Ngày sai định dạng (" + dateStr + ").");
                        continue;
                    }

                    Transaction t = new Transaction();
                    t.setUser(user);
                    t.setDescription(description);
                    t.setAmount(amount);
                    t.setType(type);
                    t.setDate(date);

                    transactionService.save(t);
                    successCount++;

                } catch (Exception ex) {
                    errorList.add("❌ Dòng " + lineNumber + ": Lỗi không xác định.");
                }
            }

        } catch (Exception e) {
            model.addAttribute("error", "❌ Lỗi đọc file: " + e.getMessage());
            return "import-form";
        }

        model.addAttribute("success", "✅ Nhập thành công " + successCount + " giao dịch.");
        model.addAttribute("errors", errorList);
        return "import-form";
    }
}
