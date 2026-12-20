;; BatchReplaceText: replace text in every TEXT and MTEXT object in Model Space,
;; across all DWG files in one folder. Each file is saved and closed.
;; Matching is case-sensitive and replaces every occurrence.
;; Always run on a copy of the drawings.
(defun c:BatchReplaceText ( / folder findStr replaceStr files acadApp doc ms old new pos start cnt)
  (vl-load-com)

  ;; User input
  (setq folder (getstring T "\nEnter folder path containing DWG files: "))
  (setq findStr (getstring T "\nEnter text to find (case-sensitive): "))
  (setq replaceStr (getstring T "\nEnter replacement text: "))

  ;; Remove a trailing backslash
  (if (= (substr folder (strlen folder)) "\\")
    (setq folder (substr folder 1 (- (strlen folder) 1)))
  )

  ;; List the DWG files
  (setq files (vl-directory-files folder "*.dwg" 1))
  (cond
    ((= findStr "") (princ "\nNothing to find."))
    ((not files) (princ "\nNo DWG files found."))
    (T
      (setq acadApp (vlax-get-acad-object))
      ;; Process each file
      (foreach f files
        (setq cnt 0)
        (setq doc (vla-open (vla-get-Documents acadApp) (strcat folder "\\" f)))
        (setq ms (vla-get-ModelSpace doc))

        ;; Edit every TEXT and MTEXT in Model Space
        (vlax-for obj ms
          (if (member (vla-get-objectname obj) '("AcDbText" "AcDbMText"))
            (progn
              (setq old (vla-get-TextString obj) new old start 0)
              (while (setq pos (vl-string-search findStr new start))
                (setq new (strcat (substr new 1 pos) replaceStr (substr new (+ pos 1 (strlen findStr))))
                      start (+ pos (strlen replaceStr))
                      cnt (1+ cnt))
              )
              (if (/= new old) (vl-catch-all-apply 'vla-put-TextString (list obj new)))
            )
          )
        )

        ;; Save and close the file
        (vla-save doc)
        (vla-close doc)
        (princ (strcat "\n" (itoa cnt) " replacements in " f))
      )
      (princ "\nAll files processed and saved.")
    )
  )
  (princ)
)
