//package com.example.DOAN.JAVA.repository;
//
//import com.example.DOAN.JAVA.model.PasswordResetToken;
//import com.example.DOAN.JAVA.model.User;
//import org.springframework.data.jpa.repository.JpaRepository;
//import java.util.Optional;
//
//public interface PasswordResetTokenRepository extends JpaRepository<PasswordResetToken, Long> {
//    Optional<PasswordResetToken> findByToken(String token);
//    void deleteByUser(User user);
//}
