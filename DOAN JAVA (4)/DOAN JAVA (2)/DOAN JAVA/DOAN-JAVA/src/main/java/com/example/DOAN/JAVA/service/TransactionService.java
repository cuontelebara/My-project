package com.example.DOAN.JAVA.service;
import com.example.DOAN.JAVA.model.Transaction;
import com.example.DOAN.JAVA.model.User;
import com.example.DOAN.JAVA.repository.TransactionRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.data.domain.Page;
import org.springframework.data.domain.Pageable; // ✅ import đúng
import org.springframework.stereotype.Service;
import org.springframework.web.multipart.MultipartFile;

import java.io.BufferedReader;
import java.io.InputStreamReader;
import java.time.format.TextStyle;
import java.time.LocalDate;
import java.util.*;
import java.util.stream.Collectors;

@Service
@RequiredArgsConstructor
public class TransactionService {

    private final TransactionRepository transactionRepository;

    public List<Transaction> getAllByUser(User user) {
        return transactionRepository.findByUser(user);
    }

    public int getIncome(User user) {
        return Optional.ofNullable(transactionRepository.totalIncome(user)).orElse(0);
    }

    public int getExpense(User user) {
        return Optional.ofNullable(transactionRepository.totalExpense(user)).orElse(0);
    }

    public int getBalance(User user) {
        return getIncome(user) - getExpense(user);
    }

    public void save(Transaction transaction) {
        transactionRepository.save(transaction);
    }

    public Map<String, Integer> getMonthlySummary(User user) {
        List<Transaction> all = transactionRepository.findByUser(user);

        return all.stream()
                .collect(Collectors.groupingBy(
                        t -> t.getDate().getMonth()
                                .getDisplayName(TextStyle.SHORT, new Locale("vi")), // Tháng dạng "Thg 7"
                        Collectors.summingInt(Transaction::getAmount)
                ));
    }
    public Transaction findByIdAndUser(Long id, User user) {
        return transactionRepository.findById(id)
                .filter(t -> t.getUser().equals(user))
                .orElse(null);
    }

    public void deleteByIdAndUser(Long id, User user) {
        Transaction transaction = findByIdAndUser(id, user);
        if (transaction != null) transactionRepository.delete(transaction);
    }

    public void updateById(Long id, User user, Transaction updated) {
        Transaction existing = findByIdAndUser(id, user);
        if (existing != null) {
            existing.setDescription(updated.getDescription());
            existing.setAmount(updated.getAmount());
            existing.setDate(updated.getDate());
            existing.setType(updated.getType());
            transactionRepository.save(existing);
        }
    }

    public List<Transaction> filterByUserAndCondition(User user, String type, Integer month) {
        return transactionRepository.findByUser(user).stream()
                .filter(t -> (type == null || type.isBlank() || t.getType().equalsIgnoreCase(type)))
                .filter(t -> (month == null || t.getDate().getMonthValue() == month))
                .toList();
    }
    public Page<Transaction> getByUserPaged(User user, Pageable pageable) {
        return transactionRepository.findByUser(user, pageable);
    }
    public List<Transaction> findByUser(User user) {
        return transactionRepository.findByUser(user);
    }


    public Page<Transaction> filterByUserTypeMonth(User user, String type, Integer month, Pageable pageable) {
        if (type != null && month != null) {
            return transactionRepository.findByUserAndTypeAndMonth(user.getId(), type, month, pageable);
        } else if (type != null) {
            return transactionRepository.findByUserAndType(user.getId(), type, pageable);
        } else if (month != null) {
            return transactionRepository.findByUserAndMonth(user.getId(), month, pageable);
        } else {
            return transactionRepository.findByUserId(user.getId(), pageable);
        }
    }

    public void importFromCsv(MultipartFile file, User user) {
        try (BufferedReader reader = new BufferedReader(new InputStreamReader(file.getInputStream()))) {
            String line;
            reader.readLine(); // Bỏ dòng header
            while ((line = reader.readLine()) != null) {
                String[] parts = line.split(",");
                if (parts.length >= 4) {
                    try {
                        Transaction t = new Transaction();
                        t.setDate(LocalDate.parse(parts[0]));
                        t.setDescription(parts[1]);
                        t.setAmount(Integer.parseInt(parts[2]));
                        t.setType(parts[3].trim().toUpperCase());
                        t.setUser(user);
                        transactionRepository.save(t);
                    } catch (Exception e) {
                        // TODO: log dòng lỗi ra file hoặc List<String>
                        System.out.println("❌ Lỗi dòng: " + line);
                    }
                }
            }
        } catch (Exception e) {
            e.printStackTrace(); // Log lỗi file
        }
    }




}
