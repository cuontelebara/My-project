//package com.example.DOAN.JAVA.service;
//
//import com.example.DOAN.JAVA.model.PasswordResetToken;
//import com.example.DOAN.JAVA.model.User;
//import com.example.DOAN.JAVA.repository.PasswordResetTokenRepository;
//import jakarta.transaction.Transactional;
//import lombok.RequiredArgsConstructor;
//import org.springframework.mail.SimpleMailMessage;
//import org.springframework.mail.javamail.JavaMailSender;
//import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;
//import org.springframework.stereotype.Service;
//import org.springframework.security.core.userdetails.UsernameNotFoundException;
//
//import java.time.LocalDateTime;
//import java.util.UUID;
//
//@Service
//@RequiredArgsConstructor
//public class PasswordResetService {
//    private final PasswordResetTokenRepository tokenRepo;
//    private final UserService userService;
//    private final JavaMailSender mailSender;
//    private final BCryptPasswordEncoder passwordEncoder;
//
//    /**
//     * Tạo token mới và gửi email chứa link reset
//     */
//    public void createPasswordResetToken(String email, String appUrl) {
//        User user = userService.findByEmail(email);
//        if (user == null) {
//            throw new UsernameNotFoundException("User not found with email: " + email);
//        }
//        // Xóa token cũ nếu có
//        tokenRepo.deleteByUser(user);
//
//        String token = UUID.randomUUID().toString();
//        LocalDateTime expiry = LocalDateTime.now().plusHours(1);
//        PasswordResetToken prt = new PasswordResetToken(token, user, expiry);
//        tokenRepo.save(prt);
//
//        String resetLink = appUrl + "/reset-password?token=" + token;
//        sendEmail(user.getEmail(), resetLink);
//    }
//
//    private void sendEmail(String to, String link) {
//        SimpleMailMessage msg = new SimpleMailMessage();
//        msg.setTo(to);
//        msg.setSubject("Khôi phục mật khẩu");
//        msg.setText("Click vào link để đặt lại mật khẩu:\n" + link + "\nLink có hiệu lực 1 giờ.");
//        mailSender.send(msg);
//    }
//
//    /**
//     * Validate token và trả về User tương ứng
//     */
//    public User validatePasswordResetToken(String token) {
//        PasswordResetToken prt = tokenRepo.findByToken(token)
//                .orElseThrow(() -> new RuntimeException("Invalid password reset token"));
//        if (prt.getExpiryDate().isBefore(LocalDateTime.now())) {
//            throw new RuntimeException("Password reset token has expired");
//        }
//        return prt.getUser();
//    }
//
//    /**
//     * Đặt lại mật khẩu mới
//     */
//    @Transactional
//    public void resetPassword(User user, String newPassword) {
//        user.setPassword(passwordEncoder.encode(newPassword));
//        userService.save(user);
//        tokenRepo.deleteByUser(user);
//    }
//}
