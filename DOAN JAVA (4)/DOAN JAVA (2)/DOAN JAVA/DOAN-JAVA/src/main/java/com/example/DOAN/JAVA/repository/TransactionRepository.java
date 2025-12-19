package com.example.DOAN.JAVA.repository;

import com.example.DOAN.JAVA.model.Transaction;
import com.example.DOAN.JAVA.model.User;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;
import org.springframework.data.domain.Page;
import org.springframework.data.domain.Pageable;
import org.springframework.data.repository.query.Param;

import java.time.LocalDate;
import java.util.List;
import java.util.Optional;

public interface TransactionRepository extends JpaRepository<Transaction, Long> {

    List<Transaction> findByUser(User user);
    Page<Transaction> findByUser(User user, Pageable pageable);

    Optional<Transaction> findByIdAndUser(Long id, User user);

    void deleteByIdAndUser(Long id, User user);

    @Query("SELECT SUM(t.amount) FROM Transaction t WHERE t.user = :user AND t.type = 'INCOME'")
    Integer totalIncome(User user);

    @Query("SELECT SUM(t.amount) FROM Transaction t WHERE t.user = :user AND t.type = 'EXPENSE'")
    Integer totalExpense(User user);

    List<Transaction> findByUserAndType(User user, String type);

    List<Transaction> findByUserAndDateBetween(User user, LocalDate start, LocalDate end);

    List<Transaction> findByUserAndTypeAndDateBetween(User user, String type, LocalDate start, LocalDate end);
    @Query("SELECT t FROM Transaction t WHERE t.user.id = :userId")
    Page<Transaction> findByUserId(@Param("userId") Long userId, Pageable pageable);

    @Query("SELECT t FROM Transaction t WHERE t.user.id = :userId AND FUNCTION('MONTH', t.date) = :month")
    Page<Transaction> findByUserAndMonth(@Param("userId") Long userId, @Param("month") int month, Pageable pageable);

    @Query("SELECT t FROM Transaction t WHERE t.user.id = :userId AND t.type = :type")
    Page<Transaction> findByUserAndType(@Param("userId") Long userId, @Param("type") String type, Pageable pageable);

    @Query("SELECT t FROM Transaction t WHERE t.user.id = :userId AND t.type = :type AND FUNCTION('MONTH', t.date) = :month")
    Page<Transaction> findByUserAndTypeAndMonth(@Param("userId") Long userId,
                                                @Param("type") String type,
                                                @Param("month") int month,
                                                Pageable pageable);

}
