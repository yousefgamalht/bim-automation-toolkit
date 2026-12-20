;; CreatePointsAtBase: place a POINT at the insertion point of every block in the drawing.
(defun c:CreatePointsAtBase ( / ss count)
  (setq ss (ssget "_X" '((0 . "INSERT"))))
  (if ss
    (progn
      (setq count (sslength ss))
      (repeat count
        (setq count (1- count))
        (entmake (list '(0 . "POINT") (cons 10 (cdr (assoc 10 (entget (ssname ss count)))))))
      )
      (princ (strcat "\n" (itoa (sslength ss)) " points created."))
    )
    (princ "\nNo blocks found.")
  )
  (princ)
)
